using InvoicingService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InvoicingService.Infrastructure.Context
{
	public partial class InvoicingDbContext : DbContext
	{
		public InvoicingDbContext()
		{
		}

		public InvoicingDbContext(DbContextOptions<InvoicingDbContext> options)
			: base(options)
		{
		}

		public virtual DbSet<Client> Clients { get; set; }

		public virtual DbSet<Invoice> Invoices { get; set; }

		public virtual DbSet<InvoiceLine> InvoiceLines { get; set; }

		public virtual DbSet<Product> Products { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			modelBuilder.Entity<Client>(entity =>
			{
				entity.HasKey(e => e.Id).HasName("PK__Client__3214EC07F1549574");

				entity.ToTable("Client", tb => tb.HasTrigger("TR_Client_Touch"));

				entity.Property(e => e.Abn)
					.IsUnicode(false)
					.IsFixedLength()
					.HasMaxLength(11);
				entity.Property(e => e.CreatedAt).HasPrecision(3).HasDefaultValueSql("(sysutcdatetime())");
				entity.Property(e => e.UpdatedAt).HasPrecision(3).HasDefaultValueSql("(sysutcdatetime())");
			});

			modelBuilder.Entity<Invoice>(entity =>
			{
				entity.HasKey(e => e.Id).HasName("PK__Invoice__3214EC07EAB53E92");

				entity.ToTable("Invoice", tb => tb.HasTrigger("TR_Invoice_Touch"));

				entity.Property(e => e.CreatedAt).HasPrecision(3).HasDefaultValueSql("(sysutcdatetime())");
				entity.Property(e => e.UpdatedAt).HasPrecision(3).HasDefaultValueSql("(sysutcdatetime())");
				entity.Property(e => e.TotalAmount).HasPrecision(19, 4);

				entity.HasOne(d => d.Client).WithMany(p => p.Invoices)
					.OnDelete(DeleteBehavior.Restrict)
					.HasConstraintName("FK_Invoice_Client");
			});

			modelBuilder.Entity<InvoiceLine>(entity =>
			{
				entity.HasKey(e => e.Id).HasName("PK__InvoiceL__3214EC07CF1CF3F7");

				entity.ToTable("InvoiceLine", tb =>
				{
					tb.HasTrigger("TR_InvoiceLine_Touch");
					tb.HasTrigger("TR_Invoice_RecalcTotal");
				});

				entity.Property(e => e.CreatedAt).HasPrecision(3).HasDefaultValueSql("(sysutcdatetime())");
				entity.Property(e => e.LineTotal).HasComputedColumnSql("([Quantity]*[UnitPrice])", true);
				entity.Property(e => e.UpdatedAt).HasPrecision(3).HasDefaultValueSql("(sysutcdatetime())");
				entity.Property(e => e.UnitPrice).HasPrecision(19, 4);
				entity.Property(e => e.Quantity).HasPrecision(18, 4);

				entity.HasOne(d => d.Invoice)
					.WithMany(p => p.InvoiceLines)
					.OnDelete(DeleteBehavior.Cascade)
					.HasConstraintName("FK_InvoiceLine_Invoice");

				entity.HasOne(d => d.Product)
					.WithMany(p => p.InvoiceLines)
					.OnDelete(DeleteBehavior.Restrict)
					.HasConstraintName("FK_InvoiceLine_Product");
			});

			modelBuilder.Entity<Product>(entity =>
			{
				entity.HasKey(e => e.Id).HasName("PK__Product__3214EC07268B0703");

				entity.ToTable("Product", tb => tb.HasTrigger("TR_Product_Touch"));

				entity.Property(e => e.Price).HasPrecision(19, 4);
				entity.Property(e => e.CreatedAt).HasPrecision(3).HasDefaultValueSql("(sysutcdatetime())");
				entity.Property(e => e.IsActive).HasDefaultValue(true);
				entity.Property(e => e.UpdatedAt).HasPrecision(3).HasDefaultValueSql("(sysutcdatetime())");
			});

			modelBuilder.Entity<Client>()
				.HasIndex(e => e.Abn)
				.IsUnique();
			modelBuilder.Entity<Invoice>()
				.HasIndex(e => e.InvoiceCode)
				.IsUnique();
			modelBuilder.Entity<InvoiceLine>()
				.HasIndex(e => new { e.InvoiceId, e.LineNumber })
				.IsUnique();
			modelBuilder.Entity<Invoice>()
				.HasIndex(i => new { i.ClientId, i.InvoiceDate })
				.HasDatabaseName("IX_Invoice_Client_Date");
			modelBuilder.Entity<Invoice>()
				.ToTable(tb => tb.HasCheckConstraint(
					"CK_Invoice_DueDate", "(DueDate IS NULL OR DueDate >= InvoiceDate)"));

			OnModelCreatingPartial(modelBuilder);
		}

		partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
	}
}
