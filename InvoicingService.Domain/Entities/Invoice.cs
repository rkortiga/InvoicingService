using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoicingService.Domain.Entities
{
	[Table("Invoice")]
	public class Invoice
	{
		[Key]
		public int Id { get; set; }

		[StringLength(50)]
		public string InvoiceCode { get; set; } = null!;

		public int ClientId { get; set; }

		public DateOnly InvoiceDate { get; set; }

		public DateOnly? DueDate { get; set; }

		[Column(TypeName = "decimal(19, 4)")]
		public decimal TotalAmount { get; set; }

		public DateTime CreatedAt { get; set; }

		[StringLength(36)]
		public string? CreatedBySub { get; set; }

		[ForeignKey("ClientId")]
		[InverseProperty("Invoices")]
		public virtual Client Client { get; set; } = null!;

		[InverseProperty("Invoice")]
		public virtual ICollection<InvoiceLine> InvoiceLines { get; set; } = new List<InvoiceLine>();
	}
}
