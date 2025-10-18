using InvoicingService.Domain.Dto.Client;
using InvoicingService.Domain.Entities;

namespace InvoicingService.Domain.Interfaces.Service
{
	public interface IClientService
	{
		Task<IEnumerable<Client>> GetAllClientsAsync();

		Task<Client> GetClientByIdAsync(int id);

		Task<Client> CreateClientAsync(CreateClientDto client);

		Task<Client> UpdateClientAsync(UpdateClientDto client, int id);

		Task DeleteClientAsync(int id);
	}
}
