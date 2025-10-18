namespace InvoicingService.Domain.Dto.Client
{
	public class CreateClientDto
	{
		public string? Abn { get; set; }

		public string Name { get; set; } = null!;

		public string? Phone { get; set; }

		public string? Email { get; set; }
	}
}
