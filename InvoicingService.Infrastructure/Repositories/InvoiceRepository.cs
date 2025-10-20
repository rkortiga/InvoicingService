using InvoicingService.Domain.Entities;
using InvoicingService.Domain.Interfaces.Repository;
using InvoicingService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace InvoicingService.Infrastructure.Repositories
{
	public class InvoiceRepository : IInvoiceRepository
	{
		private readonly InvoicingDbContext _context3;

		public InvoiceRepository(InvoicingDbContext context3)
		{
			_context3 = context3;
		}

		public async Task<IEnumerable<Invoice>> GetAllInvoiceAsync()
		{
			return await _context3.Invoices.AsNoTracking()
				.Include(i => i.InvoiceLines)
				.ThenInclude(il => il.Product)
				.ToListAsync();
		}

		public async Task<Invoice> GetInvoiceByIdAsync(int id)
		{
			return await _context3.Invoices
				.Include(i => i.InvoiceLines)
				.ThenInclude(il => il.Product)
				.FirstOrDefaultAsync(i => i.Id == id);
		}

		public async Task<Invoice> CreateInvoiceAsync(Invoice invoice)
		{
			_context3.Invoices.Add(invoice);
			await _context3.SaveChangesAsync();
			return invoice;
		}

		public async Task<Invoice> UpdateInvoiceAsync(Invoice invoice)
		{
			await _context3.SaveChangesAsync();
			return invoice;
		}

		public async Task DeleteInvoiceAsync(int id)
		{
			var invoice = await _context3.Invoices.FindAsync(id);
			_context3.Invoices.Remove(invoice);
			await _context3.SaveChangesAsync();
		}
	}
}
