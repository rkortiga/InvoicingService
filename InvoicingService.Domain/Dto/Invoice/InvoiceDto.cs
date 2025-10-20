using InvoicingService.Domain.Dto.InvoiceLine;

namespace InvoicingService.Domain.Dto.Invoice
{
	public class InvoiceDto
	{
		public string InvoiceCode { get; set; } = null!;

		public int ClientId { get; set; }

		public DateOnly InvoiceDate { get; set; }

		public DateOnly? DueDate { get; set; }

		public decimal TotalAmount { get; set; }

		public List<CreateInvoiceLineDto> Lines { get; set; } = new List<CreateInvoiceLineDto>();
	}
}
