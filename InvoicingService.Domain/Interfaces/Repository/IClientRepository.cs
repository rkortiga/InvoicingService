using InvoicingService.Domain.Dto.Pagination;
using InvoicingService.Domain.Entities;

namespace InvoicingService.Domain.Interfaces.Repository
{
	public interface IClientRepository
	{
		Task<PagedResult<Client>> GetAllClientsAsync(string? search, int page, int pageSize);

		Task<Client> GetClientByIdAsync(long id);

		Task<Client> CreateClientAsync(Client client);

		Task<Client> UpdateClientAsync(Client client);

		Task<bool> DeleteClientAsync(long id);

		Task<bool> AbnExistsAsync(string abn, long? excludingId = null);

		Task<bool> ClientHasInvoicesAsync(long clientId);
	}
}
