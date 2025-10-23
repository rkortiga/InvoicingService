# Invoicing Service API

## Base Configuration
- Base URL: `/api/v1`
- Media type: `application/json`
- JSON property casing: PascalCase (for example `InvoiceCode`, `TotalCount`)
- CORS policy `AllowOrigin`: allows any origin, method, and header
- When the application runs in `Development`, Swagger UI is exposed at `/swagger`

## Authentication
- Authorization middleware is registered, but there are no `[Authorize]` attributes.
- All endpoints are currently open and require no credentials.

## Error Handling
- Errors are serialized as `application/problem+json`.
- Example payload:
```json
{
  "type": null,
  "title": "NotFound",
  "status": 404,
  "detail": "Client with id 99 not found.",
  "instance": "00-2f29d4e5555dd1df3f35ed96b4c1a0d8-4f8f5cbbc3f92d4e-00"
}
```
- Title to status mapping:
  - `ValidationError` -> 422 (invalid or missing fields, invalid dates, negative numbers)
  - `Conflict` -> 409 (duplicate ABN, SKU, invoice code, or line number)
  - `DeleteRestricted` -> 409 (entity is referenced elsewhere)
  - `NotFound` -> 404 (entity does not exist)
  - `ServerError` -> 500 (unhandled exception)
- Validation failures include a descriptive message for the rule that failed.

## Pagination and Ordering
- Collection endpoints accept `page` (default 1) and `pageSize` (default 20).
- `page` values < 1 are coerced to 1.
- `pageSize` values < 1 or > 100 fall back to 20.
- Responses wrap data in `PagedResult<T>`:
```json
{
  "Items": [ ... ],
  "Page": 1,
  "PageSize": 20,
  "TotalCount": 42
}
```
- Default ordering:
  - Clients: `Name` ascending, then `Id`.
  - Products: `Name` ascending, then `Id`.
  - Invoices: `InvoiceDate` descending, then `Id`.

## Dates and Numeric Formats
- `DateOnly` properties serialize as `YYYY-MM-DD`.
- `DateTime` properties (for example `CreatedAt`, `UpdatedAt`) are ISO 8601 timestamps with milliseconds and UTC offsets.
- Monetary values use `decimal(19,4)` precision; quantities use `decimal(18,4)`.

## Clients
### Representations
- `ClientListItem`: `Id`, `Abn`, `Name`, `Phone`, `Email`, `CreatedAt`, `UpdatedAt`.
- `Client` (detail): same fields, returned by `GET /clients/{id}` and create/update responses.

### Endpoints
#### GET `/api/v1/clients`
- Query parameters:
  - `search`: trims whitespace; matches `Name`, `Abn`, `Email`, or `Phone` (collation dependent).
  - `page`, `pageSize`.
- Returns `200 OK` with `PagedResult<ClientListItem>`.
- Sample:
```json
{
  "Items": [
    {
      "Id": 1,
      "Abn": "12345678901",
      "Name": "Acme Pty Ltd",
      "Phone": "0400123456",
      "Email": "billing@acme.test",
      "CreatedAt": "2025-01-01T12:00:00Z",
      "UpdatedAt": null
    }
  ],
  "Page": 1,
  "PageSize": 20,
  "TotalCount": 1
}
```

#### GET `/api/v1/clients/{id}`
- Returns `200 OK` with a `Client`.
- Errors: `404 NotFound` if the client does not exist.

#### POST `/api/v1/clients`
- Body (`ClientDto`):
```json
{
  "Abn": "12345678901",
  "Name": "Acme Pty Ltd",
  "Phone": "0400123456",
  "Email": "billing@acme.test"
}
```
- Rules:
  - `Name` is required and trimmed.
  - `Abn` is optional; when supplied it must contain 11 digits and pass the ABN mod-89 checksum. The value is stored with digits only.
  - `Phone` and `Email` are trimmed.
  - Duplicate ABNs return `409 Conflict`.
- Responses:
  - `201 Created` with the stored `Client`; `Location: /api/v1/clients/{id}`.
  - `422 ValidationError` for invalid name or ABN.

#### PUT `/api/v1/clients/{id}`
- Same body shape as POST.
- Responses:
  - `204 No Content` on success.
  - `404 NotFound` if the client is missing.
  - `409 Conflict` for duplicate ABN.
  - `422 ValidationError` for invalid data.

#### DELETE `/api/v1/clients/{id}`
- Responses:
  - `204 No Content` when deleted.
  - `404 NotFound` if the client does not exist.
  - `409 DeleteRestricted` if invoices reference the client.

#### GET `/api/v1/clients/{id}/invoices`
- Query parameters: `from` (`YYYY-MM-DD`), `to` (`YYYY-MM-DD`), `page`, `pageSize`.
- Returns `200 OK` with `PagedResult<InvoiceListItem>` (empty list when the client id has no invoices).

## Products
### Representations
- `ProductListItem`: `Id`, `Name`, `Sku`, `Price`, `IsActive`, `CreatedAt`, `UpdatedAt`.
- `Product`: same fields, returned by `GET /products/{id}` and create/update responses.

### Endpoints
#### GET `/api/v1/products`
- Query parameters:
  - `search`: trims whitespace; matches `Name` or `Sku`.
  - `isActive`: filter by active (true) or inactive (false).
  - `page`, `pageSize`.
- Returns `200 OK` with `PagedResult<ProductListItem>`.
- Sample item:
```json
{
  "Id": 10,
  "Name": "Widget",
  "Sku": "WGT-001",
  "Price": 49.99,
  "IsActive": true,
  "CreatedAt": "2025-01-01T12:00:00Z",
  "UpdatedAt": null
}
```

#### GET `/api/v1/products/{id}`
- Returns `200 OK` with a `Product`.
- Errors: `404 NotFound` if the product does not exist.

#### POST `/api/v1/products`
- Body (`ProductDto`):
```json
{
  "Name": "Widget",
  "Sku": "WGT-001",
  "Price": 49.99
}
```
- Rules:
  - `Name` is required and trimmed.
  - `Sku` is required, trimmed, uppercased, and must be 64 characters or fewer.
  - `Price` must be >= 0.
  - Duplicate SKUs return `409 Conflict`.
- Responses:
  - `201 Created` with the stored `Product`; `Location: /api/v1/products/{id}`.
  - `422 ValidationError` for invalid name, SKU, or price.

#### PUT `/api/v1/products/{id}`
- Same body shape and validations as POST.
- Responses:
  - `204 No Content` on success.
  - `404 NotFound` if the product is missing.
  - `409 Conflict` when the SKU belongs to another product.
  - `422 ValidationError` for invalid data.

#### PATCH `/api/v1/products/{id}/status`
- Body (`ProductStatusDto`):
```json
{ "IsActive": true }
```
- Sets the product's active flag (no change when the value already matches).
- Responses:
  - `204 No Content` on success.
  - `404 NotFound` if the product does not exist.

#### DELETE `/api/v1/products/{id}`
- Responses:
  - `204 No Content` on success.
  - `404 NotFound` if the product does not exist.
  - `409 DeleteRestricted` if invoice lines reference the product.

## Invoices
### Representations
- `InvoiceListItem`: `Id`, `InvoiceCode`, `ClientId`, `InvoiceDate`, `DueDate`, `TotalAmount`, `CreatedAt`, `UpdatedAt`.
- `InvoiceDetail`: same header fields plus `Lines`.
- `InvoiceLineDetail`: `Id`, `LineNumber`, `ProductId`, `Quantity`, `UnitPrice`, `LineTotal`, `Product` (`Id`, `Name`, `Sku`, `Price`).
- `CreateInvoiceLineDto`: `ProductId`, `Quantity`, `UnitPrice`, optional `LineNumber`.
- `UpdateInvoiceLineDto`: `Quantity`, `UnitPrice`, optional `LineNumber`.

### Endpoints
#### GET `/api/v1/invoices`
- Query parameters:
  - `clientId`: limit results to a specific client.
  - `from`: include invoices with `InvoiceDate` >= value.
  - `to`: include invoices with `InvoiceDate` <= value.
  - `page`, `pageSize`.
- Returns `200 OK` with `PagedResult<InvoiceListItem>`.

#### GET `/api/v1/invoices/{id}`
- Returns `200 OK` with an `InvoiceDetail`.
- Errors: `404 NotFound` if the invoice does not exist.
- `Lines` are ordered by `LineNumber`; `LineTotal` is computed by the database (missing totals default to 0).

#### GET `/api/v1/invoices/code/{invoiceCode}`
- Trims the supplied `invoiceCode` before lookup.
- Returns `200 OK` with an `InvoiceDetail`.
- `404 NotFound` if the code is unknown.

#### POST `/api/v1/invoices`
- Body (`CreateInvoiceDto`):
```json
{
  "InvoiceCode": "INV-0001",
  "ClientId": 1,
  "InvoiceDate": "2025-03-01",
  "DueDate": "2025-03-31",
  "Lines": [
    { "ProductId": 10, "Quantity": 3, "UnitPrice": 49.99, "LineNumber": 1 }
  ]
}
```
- Rules:
  - `InvoiceCode` is required, trimmed, and must be unique.
  - `ClientId` must reference an existing client.
  - `InvoiceDate` is required; `DueDate` is optional but must be >= `InvoiceDate`.
  - At least one line is required.
  - Each line requires `ProductId > 0`, `Quantity > 0`, and `UnitPrice >= 0`.
  - Products must exist and be active.
  - Explicit `LineNumber` values must be unique; omitted values are assigned sequentially starting at 1.
- Responses:
  - `201 Created` with the new `InvoiceDetail`; `Location: /api/v1/invoices/{id}`.
  - `409 Conflict` for duplicate invoice code or line number.
  - `422 ValidationError` for invalid dates, quantities, prices, products, or missing client.

#### PUT `/api/v1/invoices/{id}`
- Body (`UpdateInvoiceHeaderDto`):
```json
{
  "InvoiceDate": "2025-03-02",
  "DueDate": "2025-03-31"
}
```
- Updates the invoice header dates.
- Responses:
  - `204 No Content` on success.
  - `404 NotFound` if the invoice does not exist.
  - `422 ValidationError` if `DueDate` is earlier than `InvoiceDate`.

#### DELETE `/api/v1/invoices/{id}`
- Responses:
  - `204 No Content` on success.
  - `404 NotFound` if the invoice does not exist.

#### POST `/api/v1/invoices/{id}/lines`
- Body (`CreateInvoiceLineDto`):
```json
{
  "ProductId": 10,
  "Quantity": 3,
  "UnitPrice": 49.99,
  "LineNumber": 1
}
```
- Adds a line and returns `200 OK` with the updated `InvoiceDetail`.
- Validations mirror invoice creation rules (product must be active, quantity > 0, etc.).
- Errors:
  - `404 NotFound` if the invoice does not exist.
  - `409 Conflict` if the line number already exists on the invoice.
  - `422 ValidationError` for invalid quantity, unit price, or inactive product.

#### PUT `/api/v1/invoices/{id}/lines/{lineId}`
- Body (`UpdateInvoiceLineDto`):
```json
{
  "Quantity": 2,
  "UnitPrice": 59.99,
  "LineNumber": 1
}
```
- Adjusts line quantity, price, and optionally line number.
- Returns `200 OK` with the updated `InvoiceDetail`.
- Errors:
  - `404 NotFound` if the invoice or line does not exist.
  - `409 Conflict` if the new line number collides with another line.
  - `422 ValidationError` for invalid quantity or unit price.

#### DELETE `/api/v1/invoices/{id}/lines/{lineId}`
- Removes a line item.
- Responses:
  - `204 No Content` on success.
  - `404 NotFound` if the line does not exist on the invoice.

## Status Codes Overview
- `200 OK`: Successful read/update returning a payload.
- `201 Created`: Resource created, `Location` header set.
- `204 No Content`: Successful update or delete with no payload.
- `404 NotFound`: Resource missing.
- `409 Conflict` / `409 DeleteRestricted`: Business constraint violation.
- `422 Unprocessable Entity`: Validation error.
- `500 Internal Server Error`: Unexpected failure.

## Request Headers
- Requests with bodies: `Content-Type: application/json`.
- Reads: `Accept: application/json`.

## Quick Examples
- Fetch paged products:
  ```bash
  curl "http://localhost:5008/api/v1/products?page=1&pageSize=20" -H "Accept: application/json"
  ```
- Create product:
  ```bash
  curl -X POST "http://localhost:5008/api/v1/products" \
    -H "Content-Type: application/json" \
    -d '{"Name":"Widget","Sku":"WGT-001","Price":49.99}'
  ```
- Create invoice:
  ```bash
  curl -X POST "http://localhost:5008/api/v1/invoices" \
    -H "Content-Type: application/json" \
    -d '{"InvoiceCode":"INV-0001","ClientId":1,"InvoiceDate":"2025-03-01","Lines":[{"ProductId":10,"Quantity":3,"UnitPrice":49.99}]}'
  ```



