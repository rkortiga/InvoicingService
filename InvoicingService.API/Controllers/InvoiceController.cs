using InvoicingService.Domain.Dto.Invoice;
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

		[HttpGet]
		public async Task<IActionResult> GetInvoices()
		{
			var invoices = await _invoiceService.GetAllInvoiceAsync();
			return Ok(invoices);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetInvoice(int id)
		{
			var invoice = await _invoiceService.GetInvoiceByIdAsync(id);
			return Ok(invoice);
		}

		[HttpPost]
		public async Task<IActionResult> CreateInvoice([FromBody] InvoiceDto invoice)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			var newInvoice = await _invoiceService.CreateInvoiceAsync(invoice);
			return Ok(newInvoice);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateInvoice([FromBody] InvoiceDto invoice, int id)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			await _invoiceService.UpdateInvoiceAsync(invoice, id);
			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteInvoice(int id)
		{
			await _invoiceService.DeleteInvoiceAsync(id);
			return NoContent();
		}
	}
}
