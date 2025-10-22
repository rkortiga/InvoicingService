using InvoicingService.Domain.Dto.InvoiceLine;
using System.ComponentModel.DataAnnotations;

namespace InvoicingService.Domain.Dto.Invoice
{
	public class CreateInvoiceDto
	{
		[Required]
		public string InvoiceCode { get; set; } = null!;

		[Required]
		public long ClientId { get; set; }

		[Required]
		public DateOnly InvoiceDate { get; set; }

		public DateOnly? DueDate { get; set; }

		[MinLength(1)]
		public List<CreateInvoiceLineDto> Lines { get; set; } = new List<CreateInvoiceLineDto>();
	}
}
