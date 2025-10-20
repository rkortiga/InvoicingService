using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoicingService.Domain.Entities
{
	[Table("Product")]
	public class Product
	{
		[Key]
		public long Id { get; set; }

		[StringLength(200)]
		public string Name { get; set; } = null!;

		[StringLength(64)]
		public string Sku { get; set; } = null!;

		[Column(TypeName = "decimal(19, 4)")]
		public decimal Price { get; set; }

		public bool IsActive { get; set; }

		public DateTime CreatedAt { get; set; }

		public DateTime? UpdatedAt { get; set; }

		[InverseProperty("Product")]
		public virtual ICollection<InvoiceLine> InvoiceLines { get; set; } = new List<InvoiceLine>();
	}
}
