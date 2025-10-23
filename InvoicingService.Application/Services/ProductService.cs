using InvoicingService.Application.Helpers;
using InvoicingService.Domain.Dto.Pagination;
using InvoicingService.Domain.Dto.Product;
using InvoicingService.Domain.Entities;
using InvoicingService.Domain.Exceptions;
using InvoicingService.Domain.Interfaces.Repository;
using InvoicingService.Domain.Interfaces.Service;

namespace InvoicingService.Application.Services
{
	public class ProductService : IProductService
	{
		private readonly IProductRepository _productRepository;

		public ProductService(IProductRepository productRepository)
		{
			_productRepository = productRepository;
		}

		public async Task<PagedResult<ProductListItemDto>> GetAllProductsAsync(string? search,
		                                                                       bool? isActive,
		                                                                       int page,
		                                                                       int pageSize)
		{
			var result = await _productRepository.GetAllProductsAsync(search, isActive, page, pageSize);
			return new PagedResult<ProductListItemDto>
			{
				Items = result.Items.Select(p => new ProductListItemDto
				{
					Id = p.Id,
					Name = p.Name,
					Sku = p.Sku,
					Price = p.Price,
					IsActive = p.IsActive,
					CreatedAt = p.CreatedAt,
					UpdatedAt = p.UpdatedAt
				}).ToList(),
				Page = result.Page,
				PageSize = result.PageSize,
				TotalCount = result.TotalCount
			};
		}

		public async Task<Product> GetProductByIdAsync(long id)
		{
			var product = await _productRepository.GetProductByIdAsync(id);
			return product ?? throw new KeyNotFoundException($"Product with id {id} not found");
		}

		public async Task<Product> CreateProductAsync(ProductDto product)
		{
			var name = product.Name.Trim();
			var sku = SkuHelper.NormalizeSku(product.Sku);

			SkuHelper.GuardName(name);
			SkuHelper.GuardSku(sku);
			SkuHelper.GuardPrice(product.Price);

			if (await _productRepository.SkuExistsAsync(sku))
			{
				throw new ConflictException("SKU already exists.");
			}

			var newProduct = new Product
			{
				Name = name!,
				Sku = sku,
				Price = product.Price,
				IsActive = true
			};

			return await _productRepository.CreateProductAsync(newProduct);
		}

		public async Task<Product> UpdateProductAsync(ProductDto product, long id)
		{
			var existingProduct = await _productRepository.GetProductByIdAsync(id)
			                      ?? throw new KeyNotFoundException($"Product {id} not found.");

			var name = product.Name?.Trim();
			var sku = SkuHelper.NormalizeSku(product.Sku);

			SkuHelper.GuardName(name);
			SkuHelper.GuardSku(sku);
			SkuHelper.GuardPrice(product.Price);

			if (await _productRepository.SkuExistsAsync(sku, id))
			{
				throw new ConflictException("SKU already exists.");
			}

			existingProduct.Name = name;
			existingProduct.Sku = sku;
			existingProduct.Price = product.Price;
			existingProduct.UpdatedAt = DateTime.UtcNow;
			await _productRepository.UpdateProductAsync(existingProduct);

			return existingProduct;
		}

		public async Task DeleteProductAsync(long id)
		{
			if (await _productRepository.IsProductInUseAsync(id))
			{
				throw new DeleteRestrictedException("Product is referenced by invoice lines and cannot be deleted.");
			}

			var deleted = await _productRepository.DeleteProductAsync(id);
			if (!deleted)
			{
				throw new KeyNotFoundException("Product not found");
			}
		}

		public async Task UpdateStatusAsync(long id, bool isActive)
		{
			var existingProduct = await _productRepository.GetProductByIdAsync(id)
			                      ?? throw new KeyNotFoundException($"Product {id} not found.");

			if (existingProduct.IsActive == isActive) return;
			existingProduct.IsActive = isActive;
			existingProduct.UpdatedAt = DateTime.UtcNow;

			await _productRepository.UpdateProductAsync(existingProduct);
		}
	}
}
