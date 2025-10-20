using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoicingService.Domain.Entities
{
	[Table("Client")]
	public class Client
	{
		[Key]
		public long Id { get; set; }

		[StringLength(11)]
		public string Abn { get; set; } = null!;

		[StringLength(255)]
		public string Name { get; set; } = null!;

		[StringLength(25)]
		public string? Phone { get; set; }

		[StringLength(254)]
		public string? Email { get; set; }

		public DateTime CreatedAt { get; set; }

		public DateTime? UpdatedAt { get; set; }

		[InverseProperty("Client")]
		public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
	}
}
