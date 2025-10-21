namespace InvoicingService.Domain.Dto.InvoiceLine
{
	public class InvoiceLineDto
	{
		public int ProductId { get; set; }

		public decimal Quantity { get; set; }

		public decimal? UnitPrice { get; set; }

		public long LineNumber { get; set; }

		public decimal LineTotal { get; set; }
	}
}
