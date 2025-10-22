using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoicingService.Domain.Entities
{
	[Table("InvoiceLine")]
	public class InvoiceLine
	{
		[Key]
		public long Id { get; set; }

		public long InvoiceId { get; set; }

		public long ProductId { get; set; }

		public long LineNumber { get; set; }

		[Column(TypeName = "decimal(18, 4)")]
		public decimal Quantity { get; set; }

		[Column(TypeName = "decimal(19, 4)")]
		public decimal UnitPrice { get; set; }

		[Column(TypeName = "decimal(38, 8)")]
		[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
		public decimal? LineTotal { get; set; }

		public DateTime CreatedAt { get; set; }

		public DateTime? UpdatedAt { get; set; }

		[ForeignKey("InvoiceId")]
		[InverseProperty("InvoiceLines")]
		public virtual Invoice Invoice { get; set; } = null!;

		[ForeignKey("ProductId")]
		[InverseProperty("InvoiceLines")]
		public virtual Product Product { get; set; } = null!;
	}
}
