using InvoicingService.Domain.Dto.Pagination;
using InvoicingService.Domain.Dto.Product;
using InvoicingService.Domain.Entities;

namespace InvoicingService.Domain.Interfaces.Repository
{
	public interface IProductRepository
	{
		Task<PagedResult<ProductListItemDto>> GetAllProductsAsync(string? search, bool? isActive, int page, int pageSize);

		Task<Product?> GetProductByIdAsync(long id);

		Task<Product> CreateProductAsync(Product product);

		Task<Product> UpdateProductAsync(Product product);

		Task<bool> DeleteProductAsync(long id);

		Task<bool> SkuExistsAsync(string normalizedSku, long? excludingId = null);

		Task<HashSet<long>> GetActiveProductIdsAsync(IEnumerable<long> productIds);
	}
}
