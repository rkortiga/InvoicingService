using InvoicingService.Domain.Dto.Pagination;
using InvoicingService.Domain.Dto.Product;
using InvoicingService.Domain.Entities;

namespace InvoicingService.Domain.Interfaces.Service
{
	public interface IProductService
	{
		Task<PagedResult<ProductListItemDto>> GetAllProductsAsync(string? search, bool? isActive, int page, int pageSize);

		Task<Product> GetProductByIdAsync(long id);

		Task<Product> CreateProductAsync(ProductDto product);

		Task<Product> UpdateProductAsync(ProductDto product, long id);

		Task UpdateStatusAsync(long id, bool isActive);

		Task DeleteProductAsync(long id);
	}
}
