namespace InvoicingService.Domain.Dto.Invoice
{
	public class UpdateInvoiceHeaderDto
	{
		public DateOnly InvoiceDate { get; set; }

		public DateOnly? DueDate { get; set; }
	}
}
