using InvoicingService.Domain.Dto.Invoice;
using InvoicingService.Domain.Dto.InvoiceLine;
using InvoicingService.Domain.Interfaces.Service;
using Microsoft.AspNetCore.Mvc;

namespace InvoicingService.Controllers
{
	[ApiController]
	[Route("api/v1/invoices")]
	[Produces("application/json")]
	public class InvoiceController : ControllerBase
	{
		private readonly IInvoiceService _invoiceService;

		public InvoiceController(IInvoiceService invoiceService)
		{
			_invoiceService = invoiceService;
		}

		/// <summary>
		///     Invoice endpoints
		/// </summary>
		[HttpGet]
		public async Task<IActionResult> GetInvoices([FromQuery] long? clientId,
		                                             [FromQuery] DateOnly? from,
		                                             [FromQuery] DateOnly? to,
		                                             [FromQuery] int page = 1,
		                                             [FromQuery] int pageSize = 20)
		{
			var invoices = await _invoiceService.GetAllInvoicesAsync(clientId, from, to, page, pageSize);
			return Ok(invoices);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetInvoice(long id)
		{
			var invoice = await _invoiceService.GetInvoiceByIdAsync(id);
			return Ok(invoice);
		}

		[HttpGet("code/{invoiceCode}")]
		public async Task<IActionResult> GetInvoiceByCode(string invoiceCode)
		{
			var invoiceDetail = await _invoiceService.GetInvoiceDetailByCodeAsync(invoiceCode);
			return Ok(invoiceDetail);
		}

		[HttpPost]
		public async Task<IActionResult> CreateInvoice([FromBody] CreateInvoiceDto invoice)
		{
			var created = await _invoiceService.CreateInvoiceAsync(invoice);
			return CreatedAtAction(nameof(GetInvoice), new { id = created.Id }, created);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateInvoice(long id, [FromBody] UpdateInvoiceHeaderDto invoice)
		{
			await _invoiceService.UpdateInvoiceHeaderAsync(id, invoice);
			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteInvoice(long id)
		{
			await _invoiceService.DeleteInvoiceAsync(id);
			return NoContent();
		}

		/// <summary>
		///     Invoice line endpoints
		/// </summary>
		[HttpPost("{id}/lines")]
		public async Task<IActionResult> CreateInvoiceLine(long id, [FromBody] CreateInvoiceLineDto line)
		{
			var created = await _invoiceService.CreateInvoiceLineAsync(id, line);
			return Ok(created);
		}

		[HttpPut("{id}/lines/{lineId}")]
		public async Task<IActionResult> UpdateInvoiceLine(long id, long lineId, [FromBody] UpdateInvoiceLineDto line)
		{
			var updated = await _invoiceService.UpdateInvoiceLineAsync(id, lineId, line);
			return Ok(updated);
		}

		[HttpDelete("{id}/lines/{lineId}")]
		public async Task<IActionResult> DeleteInvoiceLine(long id, long lineId)
		{
			await _invoiceService.DeleteInvoiceLineAsync(id, lineId);
			return NoContent();
		}
	}
}
