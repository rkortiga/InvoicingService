/*** Invoicing Service - Database creation script ***/

/*** DB CREATION ***/
CREATE DATABASE InvoicingDb;
GO

USE InvoicingDb;
GO

CREATE OR ALTER FUNCTION dbo.IsValidABN (@abn CHAR(11))
RETURNS BIT
WITH SCHEMABINDING
AS
BEGIN
    IF @abn IS NULL OR LEN(@abn) <> 11 OR PATINDEX('%[^0-9]%', @abn) > 0 RETURN 0;

    DECLARE @w TABLE (pos INT PRIMARY KEY, w INT);
    INSERT INTO @w (pos, w) VALUES
        (1, 10), (2, 1), (3, 3), (4, 5), (5, 7), (6, 9), (7, 11), (8, 13), (9, 15), (10, 17), (11, 19);

    DECLARE @sum INT = 0;
    DECLARE @i INT = 1;

    WHILE @i <= 11
    BEGIN
        DECLARE @d INT = CONVERT(INT, SUBSTRING(@abn, @i, 1));
        IF @i = 1 SET @d = @d - 1;
        SELECT @sum += @d * w FROM @w WHERE pos = @i;
        SET @i += 1;
    END;

    RETURN CASE WHEN (@sum % 89) = 0 THEN 1 ELSE 0 END;
END;
GO

CREATE TABLE dbo.Client
(
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    Abn CHAR(11) NOT NULL UNIQUE,
    CONSTRAINT CK_Client_Abn_Numeric CHECK (Abn NOT LIKE '%[^0-9]%'),
    CONSTRAINT CK_Client_Abn_Valid CHECK (dbo.IsValidABN(Abn) = 1),
    Name NVARCHAR(255) NOT NULL,
    Phone NVARCHAR(25) NULL,
    Email NVARCHAR(254) NULL,
    CreatedAt DATETIME2(3) NOT NULL
        CONSTRAINT DF_Client_CreatedAt DEFAULT (SYSUTCDATETIME()),
    UpdatedAt DATETIME2(3) NULL
);
GO

CREATE TABLE dbo.Product
(
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(200) NOT NULL,
    Sku NVARCHAR(64) NOT NULL UNIQUE,
    Price DECIMAL(19,4) NOT NULL
        CONSTRAINT DF_Product_Price DEFAULT (0),
    CONSTRAINT CK_Product_Price_NonNegative CHECK (Price >= 0),
    IsActive BIT NOT NULL
        CONSTRAINT DF_Product_IsActive DEFAULT (1),
    CreatedAt DATETIME2(3) NOT NULL
        CONSTRAINT DF_Product_CreatedAt DEFAULT (SYSUTCDATETIME()),
    UpdatedAt DATETIME2(3) NULL
);
GO

CREATE TABLE dbo.Invoice
(
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    InvoiceCode NVARCHAR(50) NOT NULL UNIQUE,
    ClientId BIGINT NOT NULL
        CONSTRAINT FK_Invoice_Client FOREIGN KEY REFERENCES dbo.Client (Id),
    InvoiceDate DATE NOT NULL,
    DueDate DATE NULL,
    CONSTRAINT CK_Invoice_DueDate CHECK (DueDate IS NULL OR DueDate >= InvoiceDate),
    TotalAmount DECIMAL(19,4) NOT NULL
        CONSTRAINT DF_Invoice_TotalAmount DEFAULT (0),
    CONSTRAINT CK_Invoice_Total_NonNegative CHECK (TotalAmount >= 0),
    CreatedAt DATETIME2(3) NOT NULL
        CONSTRAINT DF_Invoice_CreatedAt DEFAULT (SYSUTCDATETIME()),
    UpdatedAt DATETIME2(3) NULL
);
GO

CREATE INDEX IX_Invoice_Client_Date ON dbo.Invoice (ClientId, InvoiceDate);
GO

CREATE TABLE dbo.InvoiceLine
(
    Id BIGINT IDENTITY(1,1) PRIMARY KEY,
    InvoiceId BIGINT NOT NULL
        CONSTRAINT FK_InvoiceLine_Invoice FOREIGN KEY REFERENCES dbo.Invoice (Id) ON DELETE CASCADE,
    ProductId BIGINT NOT NULL
        CONSTRAINT FK_InvoiceLine_Product FOREIGN KEY REFERENCES dbo.Product (Id),
    LineNumber BIGINT NOT NULL,
    Quantity DECIMAL(18,4) NOT NULL
        CONSTRAINT CK_InvoiceLine_Quantity_NonNegative CHECK (Quantity >= 0),
    UnitPrice DECIMAL(19,4) NOT NULL
        CONSTRAINT CK_InvoiceLine_UnitPrice_NonNegative CHECK (UnitPrice >= 0),
    LineTotal AS (Quantity * UnitPrice) PERSISTED,
    CONSTRAINT CK_InvoiceLine_LineTotal_NonNegative CHECK (LineTotal >= 0),
    CreatedAt DATETIME2(3) NOT NULL
        CONSTRAINT DF_InvoiceLine_CreatedAt DEFAULT (SYSUTCDATETIME()),
    UpdatedAt DATETIME2(3) NULL,
    CONSTRAINT UQ_InvoiceLine_Invoice_Line UNIQUE (InvoiceId, LineNumber)
);
GO

CREATE INDEX IX_InvoiceLine_InvoiceId ON dbo.InvoiceLine (InvoiceId);
CREATE INDEX IX_InvoiceLine_ProductId ON dbo.InvoiceLine (ProductId);
GO

/*** Trigger to keep Invoice.TotalAmount in sync ***/
CREATE OR ALTER TRIGGER dbo.TR_Invoice_RecalcTotal
ON dbo.InvoiceLine
AFTER INSERT, UPDATE, DELETE
AS
BEGIN
    SET NOCOUNT ON;

    WITH changed AS (
        SELECT DISTINCT InvoiceId FROM inserted
        UNION
        SELECT DISTINCT InvoiceId FROM deleted
    )
    UPDATE i
    SET i.TotalAmount = COALESCE(t.SumTotal, 0)
    FROM dbo.Invoice AS i
    JOIN changed AS c ON c.InvoiceId = i.Id
    OUTER APPLY (
        SELECT SUM(il.LineTotal) AS SumTotal
        FROM dbo.InvoiceLine AS il
        WHERE il.InvoiceId = i.Id
    ) AS t;
END;
GO

/*** Touch triggers to manage UpdatedAt ***/
CREATE OR ALTER TRIGGER dbo.TR_Client_Touch
ON dbo.Client
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(UpdatedAt) RETURN;
    UPDATE c
    SET UpdatedAt = SYSUTCDATETIME()
    FROM dbo.Client AS c
    JOIN inserted AS i ON i.Id = c.Id;
END;
GO

CREATE OR ALTER TRIGGER dbo.TR_Product_Touch
ON dbo.Product
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(UpdatedAt) RETURN;
    UPDATE p
    SET UpdatedAt = SYSUTCDATETIME()
    FROM dbo.Product AS p
    JOIN inserted AS i ON i.Id = p.Id;
END;
GO

CREATE OR ALTER TRIGGER dbo.TR_Invoice_Touch
ON dbo.Invoice
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(UpdatedAt) RETURN;
    UPDATE x
    SET UpdatedAt = SYSUTCDATETIME()
    FROM dbo.Invoice AS x
    JOIN inserted AS i ON i.Id = x.Id;
END;
GO

CREATE OR ALTER TRIGGER dbo.TR_InvoiceLine_Touch
ON dbo.InvoiceLine
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;
    IF UPDATE(UpdatedAt) RETURN;
    UPDATE x
    SET UpdatedAt = SYSUTCDATETIME()
    FROM dbo.InvoiceLine AS x
    JOIN inserted AS i ON i.Id = x.Id;
END;
GO

/*** Enable OPTIMIZE_FOR_SEQUENTIAL_KEY on clustered PKs ***/
DECLARE @sql NVARCHAR(MAX) = N'';

SELECT @sql = STRING_AGG(
    N'ALTER INDEX ' + QUOTENAME(i.name) +
    N' ON ' + QUOTENAME(s.name) + N'.' + QUOTENAME(t.name) +
    N' SET (OPTIMIZE_FOR_SEQUENTIAL_KEY = ON);',
    CHAR(10)
)
FROM sys.indexes AS i
JOIN sys.tables AS t ON t.object_id = i.object_id
JOIN sys.schemas AS s ON s.schema_id = t.schema_id
WHERE i.is_primary_key = 1
  AND i.type_desc = 'CLUSTERED'
  AND s.name = 'dbo';

IF (@sql IS NOT NULL AND LEN(@sql) > 0)
    EXEC sys.sp_executesql @sql;
GO
