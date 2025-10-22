using InvoicingService.Application.Helpers;
using InvoicingService.Domain.Dto.Client;
using InvoicingService.Domain.Dto.Pagination;
using InvoicingService.Domain.Entities;
using InvoicingService.Domain.Exceptions;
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
			var normalizedAbn = AbnValidator.NormalizeAbn(client.Abn);

			if (!string.IsNullOrWhiteSpace(client.Abn) && !AbnValidator.IsValid(client.Abn))
			{
				throw new ArgumentException("Invalid ABN: must be 11 digits and pass the mod-89 checksum.",
					nameof(client.Abn));
			}

			var name = client.Name?.Trim();
			ClientHelper.GuardName(name);

			if (await _clientRepository.AbnExistsAsync(normalizedAbn))
			{
				throw new ConflictException("ABN already exists.");
			}

			var newClient = new Client
			{
				Abn = normalizedAbn,
				Name = name!,
				Email = ClientHelper.NormalizeEmail(client.Email),
				Phone = ClientHelper.NormalizePhone(client.Phone)
			};

			return await _clientRepository.CreateClientAsync(newClient);
		}

		public async Task<Client> UpdateClientAsync(ClientDto client, long id)
		{
			var normalizedAbn = AbnValidator.NormalizeAbn(client.Abn);

			var existingClient = await _clientRepository.GetClientByIdAsync(id) ??
			                     throw new KeyNotFoundException($"Client with id {id} not found.");

			if (!string.IsNullOrWhiteSpace(client.Abn) && !AbnValidator.IsValid(client.Abn))
			{
				throw new ArgumentException("Invalid ABN: must be 11 digits and pass the mod-89 checksum.",
					nameof(client.Abn));
			}

			var name = client.Name?.Trim();
			ClientHelper.GuardName(name);

			if (await _clientRepository.AbnExistsAsync(normalizedAbn, id))
			{
				throw new ConflictException("ABN already exists.");
			}

			existingClient.Abn = normalizedAbn;
			existingClient.Name = name!;
			existingClient.Email = ClientHelper.NormalizeEmail(client.Email);
			existingClient.Phone = ClientHelper.NormalizePhone(client.Phone);
			existingClient.UpdatedAt = DateTime.UtcNow;
			await _clientRepository.UpdateClientAsync(existingClient);

			return existingClient;
		}

		public async Task DeleteClientAsync(long id)
		{
			if (await _clientRepository.ClientHasInvoicesAsync(id))
			{
				throw new DeleteRestrictedException("Client has invoices and cannot be deleted.");
			}

			var deleted = await _clientRepository.DeleteClientAsync(id);
			if (!deleted)
			{
				throw new KeyNotFoundException("Client not found");
			}
		}

		public async Task<PagedResult<ClientListItemDto>> GetAllClientsAsync(string? search, int page, int pageSize)
		{
			var result = await _clientRepository.GetAllClientsAsync(search, page, pageSize);
			return new PagedResult<ClientListItemDto>
			{
				Items = result.Items.Select(c => new ClientListItemDto
				{
					Id = c.Id,
					Abn = c.Abn,
					Name = c.Name,
					Phone = c.Phone,
					Email = c.Email,
					CreatedAt = c.CreatedAt,
					UpdatedAt = c.UpdatedAt
				}).ToList(),
				Page = result.Page,
				PageSize = result.PageSize,
				TotalCount = result.TotalCount
			};
		}
	}
}
