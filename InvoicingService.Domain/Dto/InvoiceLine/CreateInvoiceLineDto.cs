namespace InvoicingService.Domain.Dto.InvoiceLine
{
	public class CreateInvoiceLineDto
	{
		public int ProductId { get; set; }

		public decimal Quantity { get; set; }

		public decimal? UnitPrice { get; set; }

		public int LineNumber { get; set; }

		public decimal LineTotal { get; set; }
	}
}
