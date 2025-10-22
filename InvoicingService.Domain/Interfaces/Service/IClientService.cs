using InvoicingService.Domain.Dto.Client;
using InvoicingService.Domain.Dto.Pagination;
using InvoicingService.Domain.Entities;

namespace InvoicingService.Domain.Interfaces.Service
{
	public interface IClientService
	{
		Task<PagedResult<ClientListItemDto>> GetAllClientsAsync(string? search, int page, int pageSize);

		Task<Client> GetClientByIdAsync(long id);

		Task<Client> CreateClientAsync(ClientDto client);

		Task<Client> UpdateClientAsync(ClientDto client, long id);

		Task DeleteClientAsync(long id);
	}
}
