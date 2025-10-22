namespace InvoicingService.Domain.Dto.Product
{
	public class ProductListItemDto
	{
		public long Id { get; init; }

		public string Name { get; init; } = null!;

		public string Sku { get; init; } = null!;

		public decimal Price { get; init; }

		public bool IsActive { get; init; }

		public DateTime CreatedAt { get; init; }

		public DateTime? UpdatedAt { get; init; }
	}
}
