using InvoicingService.Domain.Dto;
using InvoicingService.Domain.Entities;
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

		public async Task<IEnumerable<Client>> GetAllClientsAsync()
		{
			return await _clientRepository.GetAllClientsAsync();
		}

		public async Task<Client> GetClientByIdAsync(int id)
		{
			var client = await _clientRepository.GetClientByIdAsync(id);
			return client;
		}

		public async Task<Client> CreateClientAsync(CreateClientDto client)
		{
			var newClient = new Client
			{
				Abn = client.Abn,
				Name = client.Name,
				Email = client.Email,
				Phone = client.Phone
			};

			var createdClient = await _clientRepository.CreateClientAsync(newClient);
			return createdClient;
		}

		public async Task<Client> UpdateClientAsync(UpdateClientDto client, int id)
		{
			var existingClient = await _clientRepository.GetClientByIdAsync(id);
			existingClient.Abn = client.Abn;
			existingClient.Name = client.Name;
			existingClient.Email = client.Email;
			existingClient.Phone = client.Phone;
			await _clientRepository.UpdateClientAsync(existingClient);

			return existingClient;
		}

		public async Task DeleteClientAsync(int id)
		{
			var existingClient = await _clientRepository.GetClientByIdAsync(id);
			await _clientRepository.DeleteClientAsync(id);
		}
	}
}
