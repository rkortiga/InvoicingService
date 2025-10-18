using InvoicingService.Domain.Entities;

namespace InvoicingService.Domain.Interfaces.Repository
{
	public interface IClientRepository
	{
		Task<IEnumerable<Client>> GetAllClientsAsync();

		Task<Client> GetClientByIdAsync(int id);

		Task<Client> CreateClientAsync(Client client);

		Task<Client> UpdateClientAsync(Client client);

		Task DeleteClientAsync(int id);
	}
}
