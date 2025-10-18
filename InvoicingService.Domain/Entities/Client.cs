using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace InvoicingService.Domain.Entities
{
	[Table("Client")]
	public class Client
	{
		[Key]
		public int Id { get; set; }

		[StringLength(11)]
		public string? Abn { get; set; }

		[StringLength(200)]
		public string Name { get; set; } = null!;

		[StringLength(20)]
		public string? Phone { get; set; }

		[StringLength(254)]
		public string? Email { get; set; }

		public DateTime CreatedAt { get; set; }

		[InverseProperty("Client")]
		public virtual ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
	}
}
