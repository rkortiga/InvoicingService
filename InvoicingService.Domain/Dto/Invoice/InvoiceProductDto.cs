namespace InvoicingService.Domain.Dto.Invoice
{
	public class InvoiceProductDto
	{
		public long Id { get; init; }

		public string Name { get; init; } = null!;

		public string Sku { get; init; } = null!;

		public decimal Price { get; init; }
	}
}
