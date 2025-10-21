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

		public async Task<IEnumerable<Invoice>> GetAllInvoiceAsync()
		{
			return await _context.Invoices.AsNoTracking()
				.Include(i => i.InvoiceLines)
				.ThenInclude(il => il.Product)
				.ToListAsync();
		}

		public async Task<Invoice> GetInvoiceByIdAsync(int id)
		{
			return await _context.Invoices
				.Include(i => i.InvoiceLines)
				.ThenInclude(il => il.Product)
				.FirstOrDefaultAsync(i => i.Id == id);
		}

		public async Task<Invoice> CreateInvoiceAsync(Invoice invoice)
		{
			_context.Invoices.Add(invoice);
			await _context.SaveChangesAsync();
			return invoice;
		}

		public async Task<Invoice> UpdateInvoiceAsync(Invoice invoice)
		{
			await _context.SaveChangesAsync();
			return invoice;
		}

		public async Task DeleteInvoiceAsync(int id)
		{
			var invoice = await _context.Invoices.FindAsync(id);
			_context.Invoices.Remove(invoice);
			await _context.SaveChangesAsync();
		}
	}
}
