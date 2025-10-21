using InvoicingService.Domain.Dto.Client;
using InvoicingService.Domain.Interfaces.Service;
using Microsoft.AspNetCore.Mvc;

namespace InvoicingService.Controllers
{
	[ApiController]
	[Route("api/v1/clients")]
	[Produces("application/json")]
	public class ClientController : ControllerBase
	{
		private readonly IClientService _clientService;

		public ClientController(IClientService clientService)
		{
			_clientService = clientService;
		}

		[HttpGet]
		public async Task<IActionResult> GetClients([FromQuery] string? search,
		                                            [FromQuery] int page = 1,
		                                            [FromQuery] int pageSize = 20)
		{
			var clients = await _clientService.GetAllClientsAsync(search, page, pageSize);
			return Ok(clients);
		}

		[HttpGet("{id}")]
		public async Task<IActionResult> GetClient(long id)
		{
			var client = await _clientService.GetClientByIdAsync(id);
			return Ok(client);
		}

		[HttpPost]
		public async Task<IActionResult> CreateClient([FromBody] ClientDto client)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			var clientCreated = await _clientService.CreateClientAsync(client);
			return CreatedAtAction(nameof(GetClient), new { id = clientCreated.Id }, clientCreated);
		}

		[HttpPut("{id}")]
		public async Task<IActionResult> UpdateClient(long id, [FromBody] ClientDto client)
		{
			if (!ModelState.IsValid)
			{
				return BadRequest(ModelState);
			}

			await _clientService.UpdateClientAsync(client, id);
			return NoContent();
		}

		[HttpDelete("{id}")]
		public async Task<IActionResult> DeleteClient(long id)
		{
			await _clientService.DeleteClientAsync(id);
			return NoContent();
		}
	}
}
