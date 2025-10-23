namespace InvoicingService.Domain.Dto.Client
{
	public class ClientListItemDto
	{
		public long Id { get; init; }

		public string Abn { get; init; } = null!;

		public string Name { get; init; } = null!;

		public string? Phone { get; init; }

		public string? Email { get; init; }

		public DateTime CreatedAt { get; init; }

		public DateTime? UpdatedAt { get; init; }
	}
}
