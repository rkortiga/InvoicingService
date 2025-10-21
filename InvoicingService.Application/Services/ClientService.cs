using InvoicingService.Domain.Dto.Client;
using InvoicingService.Domain.Dto.Pagination;
using InvoicingService.Domain.Entities;
using InvoicingService.Domain.Helpers;
using InvoicingService.Domain.Interfaces.Repository;
using InvoicingService.Domain.Interfaces.Service;

namespace InvoicingService.Application.Services
{
	public class ClientService : IClientService
	{
		private readonly IClientRepository _clientRepository;

		public ClientService(IClientRepository clientRepository)
		{
			_clientRepository = clientRepository;
		}

		public async Task<Client> GetClientByIdAsync(long id)
		{
			var client = await _clientRepository.GetClientByIdAsync(id);
			return client ?? throw new KeyNotFoundException($"Client with id {id} not found");
		}

		public async Task<Client> CreateClientAsync(ClientDto client)
		{
			if (!string.IsNullOrWhiteSpace(client.Abn) && !AbnValidator.IsValid(client.Abn))
			{
				throw new ArgumentException("Invalid ABN: must be 11 digits and pass the mod-89 checksum.",
					nameof(client.Abn));
			}

			var newClient = new Client
			{
				Abn = client.Abn!,
				Name = client.Name,
				Email = client.Email,
				Phone = client.Phone
			};

			return await _clientRepository.CreateClientAsync(newClient);
		}

		public async Task<Client> UpdateClientAsync(ClientDto client, long id)
		{
			if (!string.IsNullOrWhiteSpace(client.Abn) && !AbnValidator.IsValid(client.Abn))
			{
				throw new ArgumentException("Invalid ABN: must be 11 digits and pass the mod-89 checksum.",
					nameof(client.Abn));
			}

			var existingClient = await _clientRepository.GetClientByIdAsync(id);
			existingClient.Abn = client.Abn;
			existingClient.Name = client.Name;
			existingClient.Email = client.Email;
			existingClient.Phone = client.Phone;
			existingClient.UpdatedAt = DateTime.UtcNow;
			await _clientRepository.UpdateClientAsync(existingClient);

			return existingClient;
		}

		public async Task DeleteClientAsync(long id)
		{
			var deleted = await _clientRepository.DeleteClientAsync(id);
			if (!deleted)
			{
				throw new ApplicationException("Client not found");
			}
		}

		public async Task<PagedResult<Client>> GetAllClientsAsync(string? search, int page, int pageSize)
		{
			return await _clientRepository.GetAllClientsAsync(search, page, pageSize);
		}
	}
}
