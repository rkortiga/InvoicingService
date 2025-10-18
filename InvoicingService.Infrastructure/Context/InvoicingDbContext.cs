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
				entity.HasKey(e => e.Id).HasName("PK__Client__3214EC0755031C8E");
				entity.Property(e => e.Name).HasMaxLength(200);
				entity.Property(e => e.Phone).HasMaxLength(20);
				entity.Property(e => e.Email).HasMaxLength(254);

				entity.Property(e => e.Abn)
					.IsFixedLength()
					.HasMaxLength(11)
					.IsUnicode(false);
				entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
			});

			modelBuilder.Entity<Invoice>(entity =>
			{
				entity.Property(e => e.Id).HasDefaultValueSql("(NEXT VALUE FOR [dbo].[InvoiceIdSeq])");
				entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
				entity.Property(e => e.TotalAmount).HasPrecision(19, 4);

				entity.Property(e => e.CreatedBySub)
					.HasMaxLength(36)
					.IsUnicode(false);

				entity.HasOne(d => d.Client)
					.WithMany(p => p.Invoices)
					.HasForeignKey(d => d.ClientId)
					.OnDelete(DeleteBehavior.Restrict)
					.HasConstraintName("FK_Invoice_Client");
			});

			modelBuilder.Entity<InvoiceLine>(entity =>
			{
				entity.Property(e => e.Quantity).HasPrecision(18, 4);
				entity.Property(e => e.UnitPrice).HasPrecision(19, 4);
				entity.Property(e => e.LineTotal).HasPrecision(19, 4);
				entity.HasKey(e => e.InvoiceLineId).HasName("PK__InvoiceL__0D760AD9B900A2BE");

				entity.HasOne(d => d.Invoice)
					.WithMany(p => p.InvoiceLines)
					.HasForeignKey(d => d.InvoiceId)
					.OnDelete(DeleteBehavior.Cascade)
					.HasConstraintName("FK_InvoiceLine_Invoice");

				entity.HasOne(d => d.Product)
					.WithMany(p => p.InvoiceLines)
					.HasForeignKey(d => d.ProductId)
					.OnDelete(DeleteBehavior.Restrict)
					.HasConstraintName("FK_InvoiceLine_Product");
			});

			modelBuilder.Entity<Product>(entity =>
			{
				entity.Property(e => e.Id).HasDefaultValueSql("(NEXT VALUE FOR [dbo].[ProductIdSeq])");
				entity.Property(e => e.IsActive).HasDefaultValue(true);
				entity.Property(e => e.Price).HasPrecision(19, 4);
				entity.Property(e => e.Name).HasMaxLength(200);
				entity.Property(e => e.Sku).HasMaxLength(64);
			});

			modelBuilder.HasSequence<int>("InvoiceIdSeq").StartsAt(10182025);
			modelBuilder.HasSequence<int>("ProductIdSeq").StartsAt(102025);

			OnModelCreatingPartial(modelBuilder);
		}

		partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
	}
}
