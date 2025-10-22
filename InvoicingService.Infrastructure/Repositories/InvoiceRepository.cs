using InvoicingService.Domain.Dto.Invoice;
using InvoicingService.Domain.Dto.InvoiceLine;
using InvoicingService.Domain.Dto.Pagination;
using InvoicingService.Domain.Entities;
using InvoicingService.Domain.Interfaces.Repository;
using InvoicingService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace InvoicingService.Infrastructure.Repositories
{
	public class InvoiceRepository : IInvoiceRepository
	{
		private readonly InvoicingDbContext _context;

		public InvoiceRepository(InvoicingDbContext context)
		{
			_context = context;
		}

		public async Task<bool> InvoiceCodeExistsAsync(string code, long? excludingId = null)
		{
			return await _context.Invoices.AsNoTracking()
				.AnyAsync(i => i.InvoiceCode == code && (excludingId == null || i.Id != excludingId.Value));
		}

		public async Task<Invoice> CreateInvoiceAsync(Invoice invoice)
		{
			_context.Invoices.Add(invoice);
			await _context.SaveChangesAsync();
			return invoice;
		}

		public async Task<Invoice> UpdateInvoiceAsync(Invoice invoice)
		{
			_context.Entry(invoice).State = EntityState.Modified;
			await _context.SaveChangesAsync();
			return invoice;
		}

		public async Task<bool> DeleteInvoiceAsync(long id)
		{
			var e = await _context.Invoices.FindAsync(id);
			if (e is null) return false;
			_context.Invoices.Remove(e);
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<InvoiceLine?> GetInvoiceLineAsync(long invoiceId, long lineId)
		{
			return await _context.InvoiceLines.FirstOrDefaultAsync(l => l.Id == lineId && l.InvoiceId == invoiceId);
		}

		public async Task<InvoiceLine> CreateInvoiceLineAsync(InvoiceLine line)
		{
			_context.InvoiceLines.Add(line);
			await _context.SaveChangesAsync();
			return line;
		}

		public async Task<InvoiceLine> UpdateInvoiceLineAsync(InvoiceLine line)
		{
			_context.Entry(line).State = EntityState.Modified;
			await _context.SaveChangesAsync();
			return line;
		}

		public async Task<bool> DeleteInvoiceLineAsync(long invoiceId, long lineId)
		{
			var line = await _context.InvoiceLines
				.FirstOrDefaultAsync(l => l.Id == lineId && l.InvoiceId == invoiceId);
			if (line is null) return false;
			_context.InvoiceLines.Remove(line);
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<PagedResult<InvoiceListItemDto>> GetAllInvoicesAsync(long? clientId,
		                                                                       DateOnly? from,
		                                                                       DateOnly? to,
		                                                                       int page,
		                                                                       int pageSize)
		{
			page = page < 1 ? 1 : page;
			pageSize = pageSize is < 1 or > 100 ? 20 : pageSize;

			var query = _context.Invoices.AsNoTracking();
			if (clientId.HasValue) query = query.Where(i => i.ClientId == clientId.Value);
			if (from.HasValue) query = query.Where(i => i.InvoiceDate >= from.Value);
			if (to.HasValue) query = query.Where(i => i.InvoiceDate <= to.Value);

			var total = await query.LongCountAsync();
			var items = await query
				.OrderByDescending(i => i.InvoiceDate)
				.ThenBy(i => i.Id)
				.Skip((page - 1) * pageSize).Take(pageSize)
				.Select(i => new InvoiceListItemDto
				{
					Id = i.Id,
					InvoiceCode = i.InvoiceCode,
					ClientId = i.ClientId,
					InvoiceDate = i.InvoiceDate,
					DueDate = i.DueDate,
					TotalAmount = i.TotalAmount,
					CreatedAt = i.CreatedAt,
					UpdatedAt = i.UpdatedAt
				}).ToListAsync();

			return new PagedResult<InvoiceListItemDto>
			{
				Items = items,
				Page = page,
				PageSize = pageSize,
				TotalCount = total
			};
		}

		public async Task<InvoiceDetailDto?> GetInvoiceDetailByIdAsync(long id)
		{
			return await ProjectDetail(_context.Invoices
					.AsNoTracking()
					.Where(i => i.Id == id))
				.FirstOrDefaultAsync();
		}

		public async Task<InvoiceDetailDto?> GetInvoiceDetailByCodeAsync(string code)
		{
			return await ProjectDetail(_context.Invoices
					.AsNoTracking()
					.Where(i => i.InvoiceCode == code))
				.FirstOrDefaultAsync();
		}

		public async Task<Invoice?> GetInvoiceByIdAsync(long id)
		{
			return await _context.Invoices.Include(i => i.InvoiceLines).FirstOrDefaultAsync(i => i.Id == id);
		}

		private static IQueryable<InvoiceDetailDto> ProjectDetail(IQueryable<Invoice> query)
		{
			return query.Select(i => new InvoiceDetailDto
			{
				Id = i.Id,
				InvoiceCode = i.InvoiceCode,
				ClientId = i.ClientId,
				InvoiceDate = i.InvoiceDate,
				DueDate = i.DueDate,
				TotalAmount = i.TotalAmount,
				CreatedAt = i.CreatedAt,
				UpdatedAt = i.UpdatedAt,
				Lines = i.InvoiceLines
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
			});
		}
	}
}
