using InvoicingService.Domain.Dto.Product;
using InvoicingService.Domain.Interfaces.Service;
using Microsoft.AspNetCore.Mvc;

namespace InvoicingService.Controllers
{
	[ApiController]
	[Route("api/v1/products")]
	[Produces("application/json")]
	public class ProductController : ControllerBase
	{
		private readonly IProductService _productService;

		public ProductController(IProductService productService)
		{
			_productService = productService;
		}

		[HttpGet]
		public async Task<IActionResult> GetProducts([FromQuery] string? search,
		                                             [FromQuery] bool? isActive,
		                                             [FromQuery] int page = 1,
		                                             [FromQuery] int pageSize = 20)
		{
			var products = await _productService.GetAllProductsAsync(search, isActive, page, pageSize);
			return Ok(products);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetProduct(long id)
		{
			var product = await _productService.GetProductByIdAsync(id);
			return Ok(product);
		}

		[HttpPost]
		public async Task<IActionResult> CreateProduct([FromBody] ProductDto productDto)
		{
			var created = await _productService.CreateProductAsync(productDto);
			return CreatedAtAction(nameof(GetProduct), new { id = created.Id }, created);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateProduct(long id, [FromBody] ProductDto productDto)
		{
			await _productService.UpdateProductAsync(productDto, id);
			return NoContent();
		}

		[HttpPatch("{id}/status")]
		public async Task<IActionResult> UpdateStatus(long id, [FromBody] ProductStatusDto productStatus)
		{
			await _productService.UpdateStatusAsync(id, productStatus.IsActive);
			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteProduct(long id)
		{
			await _productService.DeleteProductAsync(id);
			return NoContent();
		}
	}
}
