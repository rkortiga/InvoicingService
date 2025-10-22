using InvoicingService.Application.Helpers;
using InvoicingService.Domain.Dto.Invoice;
using InvoicingService.Domain.Dto.Pagination;
using InvoicingService.Domain.Entities;
using InvoicingService.Domain.Interfaces.Repository;
using InvoicingService.Domain.Interfaces.Service;

namespace InvoicingService.Application.Services
{
	public class InvoiceService : IInvoiceService
	{
		private readonly IClientRepository _clientRepository;
		private readonly IInvoiceRepository _invoiceRepository;
		private readonly IProductRepository _productRepository;

		public InvoiceService(IInvoiceRepository invoiceRepository,
		                      IClientRepository clientRepository,
		                      IProductRepository productRepository)
		{
			_invoiceRepository = invoiceRepository;
			_clientRepository = clientRepository;
			_productRepository = productRepository;
		}

		public async Task<PagedResult<InvoiceListItemDto>> GetAllInvoicesAsync(
			long? clientId,
			DateOnly? from,
			DateOnly? to,
			int page,
			int pageSize)
		{
			return await _invoiceRepository.GetAllInvoicesAsync(clientId, from, to, page, pageSize);
		}

		public async Task<InvoiceDetailDto> GetInvoiceByIdAsync(long id)
		{
			return await _invoiceRepository.GetInvoiceDetailByIdAsync(id) ??
			       throw new KeyNotFoundException($"Invoice {id} not found.");
		}

		public async Task<InvoiceDetailDto> GetInvoiceDetailByCodeAsync(string invoiceCode)
		{
			return await _invoiceRepository.GetInvoiceDetailByCodeAsync(invoiceCode.Trim()) ??
			       throw new KeyNotFoundException($"Invoice '{invoiceCode}' not found.");
		}

		public async Task<InvoiceDetailDto> CreateInvoiceAsync(CreateInvoiceDto invoice)
		{
			var code = invoice.InvoiceCode?.Trim();
			if (string.IsNullOrWhiteSpace(code))
			{
				throw new ArgumentException("InvoiceCode is required.", nameof(invoice.InvoiceCode));
			}

			if (await _invoiceRepository.InvoiceCodeExistsAsync(code))
			{
				throw new InvalidOperationException("InvoiceCode already exists.");
			}
			var client = await _clientRepository.GetClientByIdAsync(invoice.ClientId);
			if (client is null)
			{
				throw new ArgumentException("Client does not exist.", nameof(invoice.ClientId));
			}

			InvoiceHelper.GuardDates(invoice.InvoiceDate, invoice.DueDate);
			InvoiceHelper.GuardLines(invoice.Lines);

			var ids = invoice.Lines.Select(l => l.ProductId).Distinct().ToArray();
			var active = await _productRepository.GetActiveProductIdsAsync(ids);
			var missingOrInactive = ids.Where(id => !active.Contains(id)).ToArray();
			if (missingOrInactive.Length > 0)
			{
				throw new ArgumentException(
					$"One or more products are missing or inactive: {string.Join(',', missingOrInactive)}",
					nameof(invoice.Lines));
			}

			var newInvoice = new Invoice
			{
				InvoiceCode = code,
				ClientId = invoice.ClientId,
				InvoiceDate = invoice.InvoiceDate,
				DueDate = invoice.DueDate,
				InvoiceLines = invoice.Lines.Select((l, idx) => new InvoiceLine
				{
					ProductId = l.ProductId,
					Quantity = l.Quantity,
					UnitPrice = l.UnitPrice,
					LineNumber = l.LineNumber ?? idx + 1
				}).ToList()
			};

			await _invoiceRepository.CreateInvoiceAsync(newInvoice);
			return (await _invoiceRepository.GetInvoiceDetailByIdAsync(newInvoice.Id))!;
		}

		public async Task UpdateInvoiceHeaderAsync(long id, UpdateInvoiceHeaderDto invoice)
		{
			var existingInvoice = await _invoiceRepository.GetInvoiceByIdAsync(id) ??
			                      throw new KeyNotFoundException($"Invoice {id} not found.");
			InvoiceHelper.GuardDates(invoice.InvoiceDate, invoice.DueDate);

			existingInvoice.InvoiceDate = invoice.InvoiceDate;
			existingInvoice.DueDate = invoice.DueDate;
			existingInvoice.UpdatedAt = DateTime.UtcNow;

			await _invoiceRepository.UpdateInvoiceAsync(existingInvoice);
		}

		public async Task DeleteInvoiceAsync(long id)
		{
			var ok = await _invoiceRepository.DeleteInvoiceAsync(id);
			if (!ok) throw new KeyNotFoundException($"Invoice {id} not found.");
		}
	}
}
