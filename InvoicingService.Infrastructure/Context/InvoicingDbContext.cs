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

				entity.Property(e => e.Abn).IsFixedLength();
				entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
				entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysutcdatetime())");
			});

			modelBuilder.Entity<Invoice>(entity =>
			{
				entity.HasKey(e => e.Id).HasName("PK__Invoice__3214EC07EAB53E92");

				entity.ToTable("Invoice", tb => tb.HasTrigger("TR_Invoice_Touch"));

				entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
				entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysutcdatetime())");

				entity.HasOne(d => d.Client).WithMany(p => p.Invoices)
					.OnDelete(DeleteBehavior.ClientSetNull)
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

				entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
				entity.Property(e => e.LineTotal).HasComputedColumnSql("([Quantity]*[UnitPrice])", true);
				entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysutcdatetime())");

				entity.HasOne(d => d.Invoice).WithMany(p => p.InvoiceLines).HasConstraintName("FK_InvoiceLine_Invoice");

				entity.HasOne(d => d.Product).WithMany(p => p.InvoiceLines)
					.OnDelete(DeleteBehavior.ClientSetNull)
					.HasConstraintName("FK_InvoiceLine_Product");
			});

			modelBuilder.Entity<Product>(entity =>
			{
				entity.HasKey(e => e.Id).HasName("PK__Product__3214EC07268B0703");

				entity.ToTable("Product", tb => tb.HasTrigger("TR_Product_Touch"));

				entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
				entity.Property(e => e.IsActive).HasDefaultValue(true);
				entity.Property(e => e.UpdatedAt).HasDefaultValueSql("(sysutcdatetime())");
			});

			OnModelCreatingPartial(modelBuilder);
		}

		partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
	}
}
