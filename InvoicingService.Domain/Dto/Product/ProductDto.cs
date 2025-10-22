namespace InvoicingService.Domain.Dto.Product
{
	public class ProductDto
	{
		public string Name { get; set; } = null!;

		public string Sku { get; set; } = null!;

		public decimal Price { get; set; }

		public bool IsActive { get; set; }
	}
}
