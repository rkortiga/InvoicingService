namespace InvoicingService.Domain.Dto
{
	public class UpdateClientDto
	{
		public int Id { get; set; }

		public string? Abn { get; set; }

		public string Name { get; set; } = null!;

		public string? Phone { get; set; }

		public string? Email { get; set; }
	}
}
