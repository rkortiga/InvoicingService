using InvoicingService.Domain.Entities;
using InvoicingService.Domain.Interfaces.Repository;
using InvoicingService.Infrastructure.Context;
using Microsoft.EntityFrameworkCore;

namespace InvoicingService.Infrastructure.Repositories
{
	public class ClientRepository : IClientRepository
	{
		private readonly InvoicingDbContext _context3;

		public ClientRepository(InvoicingDbContext context3)
		{
			_context3 = context3;
		}

		public async Task<IEnumerable<Client>> GetAllClientsAsync()
		{
			return await _context3.Clients.ToListAsync();
		}

		public async Task<Client> GetClientByIdAsync(int id)
		{
			return await _context3.Clients.FindAsync(id);
		}

		public async Task<Client> CreateClientAsync(Client client)
		{
			_context3.Clients.Add(client);
			await _context3.SaveChangesAsync();
			return client;
		}

		public async Task<Client> UpdateClientAsync(Client client)
		{
			_context3.Entry(client).State = EntityState.Modified;
			await _context3.SaveChangesAsync();
			return client;
		}

		public async Task DeleteClientAsync(int id)
		{
			var client = await _context3.Clients.FindAsync(id);
			_context3.Clients.Remove(client);
			await _context3.SaveChangesAsync();
		}
	}
}
