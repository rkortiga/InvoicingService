namespace InvoicingService.Domain.Dto.InvoiceLine
{
	public class CreateInvoiceLineDto
	{
		public long ProductId { get; set; }

		public decimal Quantity { get; set; }

		public decimal UnitPrice { get; set; }

		public long? LineNumber { get; set; }
	}
}
