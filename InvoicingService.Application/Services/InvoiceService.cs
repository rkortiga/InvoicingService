using InvoicingService.Domain.Dto.Invoice;
using InvoicingService.Domain.Entities;
using InvoicingService.Domain.Interfaces.Repository;
using InvoicingService.Domain.Interfaces.Service;

namespace InvoicingService.Application.Services
{
	public class InvoiceService : IInvoiceService
	{
		private readonly IInvoiceRepository _invoiceRepository;

		public InvoiceService(IInvoiceRepository invoiceRepository)
		{
			_invoiceRepository = invoiceRepository;
		}

		public async Task<IEnumerable<Invoice>> GetAllInvoiceAsync()
		{
			return await _invoiceRepository.GetAllInvoiceAsync();
		}

		public async Task<Invoice> GetInvoiceByIdAsync(int id)
		{
			var invoice = await _invoiceRepository.GetInvoiceByIdAsync(id);
			return invoice;
		}

		public async Task<Invoice> CreateInvoiceAsync(InvoiceDto invoice)
		{
			if (invoice.Lines == null || invoice.Lines.Count == 0)
			{
				throw new ArgumentException("Invoice must have at least one line.", nameof(invoice.Lines));
			}

			var newInvoice = new Invoice
			{
				InvoiceCode = invoice.InvoiceCode,
				ClientId = invoice.ClientId,
				InvoiceDate = invoice.InvoiceDate,
				DueDate = invoice.DueDate
			};

			var lineNo = 1;
			var total = 0m;

			foreach (var line in invoice.Lines)
			{
				if (line.UnitPrice is null)
				{
					throw new ArgumentException("UnitPrice is required for each line.", nameof(invoice.Lines));
				}

				var qty = Math.Round(line.Quantity, 4);
				var unitPrice = Math.Round(line.UnitPrice.Value, 4);
				var lineTotal = Math.Round(qty * unitPrice, 4);

				newInvoice.InvoiceLines.Add(new InvoiceLine
				{
					ProductId = line.ProductId,
					LineNumber = lineNo++,
					Quantity = qty,
					UnitPrice = unitPrice,
					LineTotal = lineTotal
				});

				total += lineTotal;
			}

			newInvoice.TotalAmount = total;

			return await _invoiceRepository.CreateInvoiceAsync(newInvoice);
		}

		public async Task<Invoice> UpdateInvoiceAsync(InvoiceDto invoice, int id)
		{
			var existingInvoice = await _invoiceRepository.GetInvoiceByIdAsync(id);
			existingInvoice.InvoiceCode = invoice.InvoiceCode;
			existingInvoice.ClientId = invoice.ClientId;
			existingInvoice.InvoiceDate = invoice.InvoiceDate;
			existingInvoice.DueDate = invoice.DueDate;
			existingInvoice.InvoiceLines.Clear();

			var lineNo = 1;
			var total = 0m;

			foreach (var line in invoice.Lines)
			{
				if (line.UnitPrice is null)
				{
					throw new ArgumentException("UnitPrice is required for each line.", nameof(invoice.Lines));
				}

				var qty = Math.Round(line.Quantity, 4);
				var unitPrice = Math.Round(line.UnitPrice.Value, 4);
				var lineTotal = Math.Round(qty * unitPrice, 4);

				existingInvoice.InvoiceLines.Add(new InvoiceLine
				{
					ProductId = line.ProductId,
					LineNumber = lineNo++,
					Quantity = qty,
					UnitPrice = unitPrice,
					LineTotal = lineTotal
				});

				total += lineTotal;
			}

			existingInvoice.TotalAmount = total;

			return await _invoiceRepository.UpdateInvoiceAsync(existingInvoice);
		}

		public async Task DeleteInvoiceAsync(int id)
		{
			await _invoiceRepository.DeleteInvoiceAsync(id);
		}
	}
}
