namespace InvoicingService.Domain.Dto.InvoiceLine
{
	public class UpdateInvoiceLineDto
	{
		public decimal Quantity { get; set; }

		public decimal UnitPrice { get; set; }

		public long? LineNumber { get; set; }
	}
}
