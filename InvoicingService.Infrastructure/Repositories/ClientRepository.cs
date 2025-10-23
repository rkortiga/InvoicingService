using InvoicingService.Domain.Dto.Pagination;
using InvoicingService.Domain.Entities;
using InvoicingService.Domain.Interfaces.Repository;
using InvoicingService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace InvoicingService.Infrastructure.Repositories
{
	public class ClientRepository : IClientRepository
	{
		private readonly InvoicingDbContext _context;

		public ClientRepository(InvoicingDbContext context)
		{
			_context = context;
		}

		public async Task<PagedResult<Client>> GetAllClientsAsync(string? search, int page, int pageSize)
		{
			page = page < 1 ? 1 : page;
			pageSize = pageSize is < 1 or > 100 ? 20 : pageSize;
			var query = _context.Clients.AsNoTracking();

			if (!string.IsNullOrWhiteSpace(search))
			{
				search = search.Trim();
				query = query.Where(c =>
					c.Name.Contains(search) ||
					c.Abn.Contains(search) ||
					(c.Email != null && c.Email.Contains(search)) ||
					(c.Phone != null && c.Phone.Contains(search)));
			}

			var total = await query.LongCountAsync();

			var items = await query
				.OrderBy(c => c.Name).ThenBy(c => c.Id)
				.Skip((page - 1) * pageSize)
				.Take(pageSize)
				.ToListAsync();

			return new PagedResult<Client>
			{
				Items = items,
				Page = page,
				PageSize = pageSize,
				TotalCount = total
			};
		}

		public async Task<Client> GetClientByIdAsync(long id)
		{
			return await _context.Clients.FindAsync(id);
		}


		public async Task<Client> CreateClientAsync(Client client)
		{
			_context.Clients.Add(client);
			await _context.SaveChangesAsync();
			return client;
		}

		public async Task<Client> UpdateClientAsync(Client client)
		{
			_context.Entry(client).State = EntityState.Modified;
			await _context.SaveChangesAsync();
			return client;
		}

		public async Task<bool> DeleteClientAsync(long id)
		{
			var client = await _context.Clients.FindAsync(id);
			if (client is null) return false;
			_context.Clients.Remove(client);
			await _context.SaveChangesAsync();
			return true;
		}

		public async Task<bool> AbnExistsAsync(string abn, long? excludingId = null)
		{
			return await _context.Clients.AsNoTracking()
				.AnyAsync(c => c.Abn == abn && (excludingId == null || c.Id != excludingId.Value));
		}

		public Task<bool> ClientHasInvoicesAsync(long id)
		{
			return _context.Invoices.AsNoTracking().AnyAsync(i => i.ClientId == id);
		}
	}
}
