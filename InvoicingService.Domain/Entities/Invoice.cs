using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoicingService.Domain.Entities
{
	[Table("Invoice")]
	public class Invoice
	{
		[Key]
		public long Id { get; set; }

		[StringLength(50)]
		public string InvoiceCode { get; set; } = null!;

		public long ClientId { get; set; }

		public DateOnly InvoiceDate { get; set; }

		public DateOnly? DueDate { get; set; }

		[Column(TypeName = "decimal(19, 4)")]
		[DatabaseGenerated(DatabaseGeneratedOption.Computed)]
		public decimal TotalAmount { get; set; }

		public DateTime CreatedAt { get; set; }

		public DateTime? UpdatedAt { get; set; }

		[ForeignKey("ClientId")]
		[InverseProperty("Invoices")]
		public virtual Client Client { get; set; } = null!;

		[InverseProperty("Invoice")]
		public virtual ICollection<InvoiceLine> InvoiceLines { get; set; } = new List<InvoiceLine>();
	}
}
