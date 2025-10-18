using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoicingService.Domain.Entities
{
	[Table("InvoiceLine")]
	public class InvoiceLine
	{
		[Key]
		public int InvoiceLineId { get; set; }

		public int InvoiceId { get; set; }

		public int ProductId { get; set; }

		public int LineNumber { get; set; }

		[Column(TypeName = "decimal(18, 4)")]
		public decimal Quantity { get; set; }

		[Column(TypeName = "decimal(19, 4)")]
		public decimal UnitPrice { get; set; }

		[Column(TypeName = "decimal(19, 4)")]
		public decimal LineTotal { get; set; }

		[ForeignKey("InvoiceId")]
		[InverseProperty("InvoiceLines")]
		public virtual Invoice Invoice { get; set; } = null!;

		[ForeignKey("ProductId")]
		[InverseProperty("InvoiceLines")]
		public virtual Product Product { get; set; } = null!;
	}
}
