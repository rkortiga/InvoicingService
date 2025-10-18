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

				entity.Property(e => e.Abn).IsFixedLength();
				entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");
			});

			modelBuilder.Entity<Invoice>(entity =>
			{
				entity.Property(e => e.Id).HasDefaultValueSql("(NEXT VALUE FOR [dbo].[InvoiceIdSeq])");
				entity.Property(e => e.CreatedAt).HasDefaultValueSql("(sysutcdatetime())");

				entity.HasOne(d => d.Client)
					.WithMany(p => p.Invoices)
					.HasForeignKey(d => d.ClientId)
					.OnDelete(DeleteBehavior.Restrict)
					.HasConstraintName("FK_Invoice_Client");
			});

			modelBuilder.Entity<InvoiceLine>(entity =>
			{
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
			});
			modelBuilder.HasSequence<int>("InvoiceIdSeq").StartsAt(10182025L);
			modelBuilder.HasSequence<int>("ProductIdSeq").StartsAt(102025L);

			OnModelCreatingPartial(modelBuilder);
		}

		partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
	}
}
