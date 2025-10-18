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

		public async Task<IEnumerable<Client>> GetAllClientsAsync()
		{
			return await _context.Clients.ToListAsync();
		}

		public async Task<Client> GetClientByIdAsync(int id)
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

		public async Task DeleteClientAsync(int id)
		{
			var client = await _context.Clients.FindAsync(id);
			_context.Clients.Remove(client);
			await _context.SaveChangesAsync();
		}
	}
}
