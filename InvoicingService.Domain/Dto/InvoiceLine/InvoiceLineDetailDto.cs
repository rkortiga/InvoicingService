using InvoicingService.Domain.Dto.Invoice;

namespace InvoicingService.Domain.Dto.InvoiceLine
{
	public class InvoiceLineDetailDto
	{
		public long Id { get; init; }

		public long LineNumber { get; init; }

		public long ProductId { get; init; }

		public decimal Quantity { get; init; }

		public decimal UnitPrice { get; init; }

		public decimal LineTotal { get; init; }

		public InvoiceProductDto Product { get; init; } = null!;
	}
}
