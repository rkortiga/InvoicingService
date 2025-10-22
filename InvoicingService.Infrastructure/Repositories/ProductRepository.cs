using InvoicingService.Domain.Dto.Pagination;
using InvoicingService.Domain.Dto.Product;
using InvoicingService.Domain.Entities;
using InvoicingService.Domain.Interfaces.Repository;
using InvoicingService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace InvoicingService.Infrastructure.Repositories
{
	public class ProductRepository : IProductRepository
	{
		private readonly InvoicingDbContext _context;

		public ProductRepository(InvoicingDbContext context)
		{
			_context = context;
		}

		public async Task<PagedResult<ProductListItemDto>> GetAllProductsAsync(string? search,
		                                                                       bool? isActive,
		                                                                       int page,
		                                                                       int pageSize)
		{
			page = page < 1 ? 1 : page;
			pageSize = pageSize is < 1 or > 100 ? 20 : pageSize;
			var query = _context.Products.AsNoTracking();

			if (!string.IsNullOrWhiteSpace(search))
			{
				search = search.Trim();
				query = query.Where(p =>
					p.Name.Contains(search) ||
					p.Sku.Contains(search));
			}

			if (isActive.HasValue)
			{
				query = query.Where(p => p.IsActive == isActive.Value);
			}

			var total = await query.LongCountAsync();
			var items = await query
				.OrderBy(p => p.Name)
				.ThenBy(p => p.Id)
				.Skip((page - 1) * pageSize)
				.Take(pageSize)
				.Select(p => new ProductListItemDto
				{
					Id = p.Id,
					Name = p.Name,
					Sku = p.Sku,
					Price = p.Price,
					IsActive = p.IsActive,
					CreatedAt = p.CreatedAt,
					UpdatedAt = p.UpdatedAt
				})
				.ToListAsync();

			return new PagedResult<ProductListItemDto>
			{
				Items = items,
				Page = page,
				PageSize = pageSize,
				TotalCount = total
			};
		}

		public async Task<Product?> GetProductByIdAsync(long id)
		{
			return await _context.Products.FindAsync(id);
		}


		public async Task<Product> CreateProductAsync(Product product)
		{
			_context.Products.Add(product);
			await _context.SaveChangesAsync();
			return product;
		}

		public async Task<Product> UpdateProductAsync(Product product)
		{
			_context.Entry(product).State = EntityState.Modified;
			await _context.SaveChangesAsync();
			return product;
		}

		public async Task<bool> DeleteProductAsync(long id)
		{
			var product = await _context.Products.FindAsync(id);
			_context.Products.Remove(product);
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<bool> SkuExistsAsync(string normalizedSku, long? excludingId = null)
		{
			return await _context.Products
				.AsNoTracking()
				.AnyAsync(p =>
					p.Sku == normalizedSku && (excludingId == null || p.Id != excludingId.Value));
		}

		public async Task<HashSet<long>> GetActiveProductIdsAsync(IEnumerable<long> productIds)
		{
			var ids = productIds?.Distinct().ToArray() ?? Array.Empty<long>();
			return (await _context.Products.AsNoTracking()
					.Where(p => ids.Contains(p.Id) && p.IsActive)
					.Select(p => p.Id)
					.ToListAsync())
				.ToHashSet();
		}
	}
}
