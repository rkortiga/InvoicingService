using InvoicingService.Application.Helpers;
using InvoicingService.Domain.Dto.Invoice;
using InvoicingService.Domain.Dto.InvoiceLine;
using InvoicingService.Domain.Dto.Pagination;
using InvoicingService.Domain.Entities;
using InvoicingService.Domain.Exceptions;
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
			var result = await _invoiceRepository.GetAllInvoicesAsync(clientId, from, to, page, pageSize);
			return new PagedResult<InvoiceListItemDto>
			{
				Items = result.Items.Select(i => new InvoiceListItemDto
				{
					Id = i.Id,
					InvoiceCode = i.InvoiceCode,
					ClientId = i.ClientId,
					InvoiceDate = i.InvoiceDate,
					DueDate = i.DueDate,
					TotalAmount = i.TotalAmount,
					CreatedAt = i.CreatedAt,
					UpdatedAt = i.UpdatedAt
				}).ToList(),
				Page = result.Page,
				PageSize = result.PageSize,
				TotalCount = result.TotalCount
			};
		}

		public async Task<InvoiceDetailDto> GetInvoiceByIdAsync(long id)
		{
			var entity = await _invoiceRepository.GetInvoiceByIdAsync(id) ??
			             throw new KeyNotFoundException($"Invoice {id} not found.");
			return MapDetail(entity);
		}

		public async Task<InvoiceDetailDto> GetInvoiceDetailByCodeAsync(string invoiceCode)
		{
			var entity = await _invoiceRepository.GetInvoiceByCodeAsync(invoiceCode.Trim()) ??
			             throw new KeyNotFoundException($"Invoice '{invoiceCode}' not found.");
			return MapDetail(entity);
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
				throw new ConflictException("InvoiceCode already exists.");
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
			var created = (await _invoiceRepository.GetInvoiceByIdAsync(newInvoice.Id))!;
			return MapDetail(created);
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

		public async Task<InvoiceDetailDto> CreateInvoiceLineAsync(long id, CreateInvoiceLineDto invoiceLine)
		{
			var invoice = await _invoiceRepository.GetInvoiceByIdAsync(id)
			              ?? throw new KeyNotFoundException($"Invoice {id} not found.");

			if (invoiceLine.ProductId <= 0)
			{
				throw new ArgumentException("productId is required.", nameof(invoiceLine.ProductId));
			}
			if (invoiceLine.Quantity <= 0)
			{
				throw new ArgumentException("quantity must be > 0.", nameof(invoiceLine.Quantity));
			}
			if (invoiceLine.UnitPrice < 0)
			{
				throw new ArgumentException("unitPrice cannot be negative.", nameof(invoiceLine.UnitPrice));
			}

			// product must exist & be active
			var active = await _productRepository.GetActiveProductIdsAsync(new[] { invoiceLine.ProductId });
			if (!active.Contains(invoiceLine.ProductId))
			{
				throw new ArgumentException($"Product {invoiceLine.ProductId} not found or inactive.",
					nameof(invoiceLine.ProductId));
			}

			// decide line number and pre-check duplicates
			var next = (invoice.InvoiceLines.Any() ? invoice.InvoiceLines.Max(l => l.LineNumber) : 0L) + 1L;
			var lineNo = invoiceLine.LineNumber ?? next;
			if (invoice.InvoiceLines.Any(l => l.LineNumber == lineNo))
			{
				throw new ConflictException($"LineNumber {lineNo} already exists for this invoice.");
			}

			await _invoiceRepository.CreateInvoiceLineAsync(new InvoiceLine
			{
				InvoiceId = id,
				ProductId = invoiceLine.ProductId,
				Quantity = invoiceLine.Quantity,
				UnitPrice = invoiceLine.UnitPrice,
				LineNumber = lineNo
			});

			return MapDetail((await _invoiceRepository.GetInvoiceByIdAsync(id))!);
		}

		public async Task<InvoiceDetailDto> UpdateInvoiceLineAsync(long invoiceId, long lineId, UpdateInvoiceLineDto line)
		{
			var existingInvoiceLine = await _invoiceRepository.GetInvoiceLineAsync(invoiceId, lineId)
			                          ?? throw new KeyNotFoundException(
				                          $"Invoice line {lineId} not found on invoice {invoiceId}.");

			if (line.Quantity <= 0) throw new ArgumentException("quantity must be > 0.", nameof(line.Quantity));
			if (line.UnitPrice < 0) throw new ArgumentException("unitPrice cannot be negative.", nameof(line.UnitPrice));

			if (line.LineNumber.HasValue && line.LineNumber.Value != existingInvoiceLine.LineNumber)
			{
				var invoice = await _invoiceRepository.GetInvoiceByIdAsync(invoiceId)
				              ?? throw new KeyNotFoundException($"Invoice {invoiceId} not found.");
				if (invoice.InvoiceLines.Any(l => l.LineNumber == line.LineNumber.Value && l.Id != lineId))
				{
					throw new ConflictException(
						$"LineNumber {line.LineNumber.Value} already exists for this invoice.");
				}
				existingInvoiceLine.LineNumber = line.LineNumber.Value;
			}

			existingInvoiceLine.Quantity = line.Quantity;
			existingInvoiceLine.UnitPrice = line.UnitPrice;

			await _invoiceRepository.UpdateInvoiceLineAsync(existingInvoiceLine);
			return MapDetail((await _invoiceRepository.GetInvoiceByIdAsync(invoiceId))!);
		}

		public async Task DeleteInvoiceLineAsync(long invoiceId, long lineId)
		{
			var ok = await _invoiceRepository.DeleteInvoiceLineAsync(invoiceId, lineId);
			if (!ok) throw new KeyNotFoundException($"Invoice line {lineId} not found on invoice {invoiceId}.");
		}

		private static InvoiceDetailDto MapDetail(Invoice invoice)
		{
			return new InvoiceDetailDto
			{
				Id = invoice.Id,
				InvoiceCode = invoice.InvoiceCode,
				ClientId = invoice.ClientId,
				InvoiceDate = invoice.InvoiceDate,
				DueDate = invoice.DueDate,
				TotalAmount = invoice.TotalAmount,
				CreatedAt = invoice.CreatedAt,
				UpdatedAt = invoice.UpdatedAt,
				Lines = invoice.InvoiceLines
					.OrderBy(l => l.LineNumber)
					.Select(l => new InvoiceLineDetailDto
					{
						Id = l.Id,
						LineNumber = l.LineNumber,
						ProductId = l.ProductId,
						Quantity = l.Quantity,
						UnitPrice = l.UnitPrice,
						LineTotal = l.LineTotal ?? 0m,
						Product = new InvoiceProductDto
						{
							Id = l.Product.Id,
							Name = l.Product.Name,
							Sku = l.Product.Sku,
							Price = l.Product.Price
						}
					}).ToList()
			};
		}
	}
}
