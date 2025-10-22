using InvoicingService.Domain.Dto.InvoiceLine;

namespace InvoicingService.Domain.Dto.Invoice
{
	public class InvoiceDetailDto
	{
		public long Id { get; init; }

		public string InvoiceCode { get; init; } = null!;

		public long ClientId { get; init; }

		public DateOnly InvoiceDate { get; init; }

		public DateOnly? DueDate { get; init; }

		public decimal TotalAmount { get; init; }

		public DateTime CreatedAt { get; init; }

		public DateTime? UpdatedAt { get; init; }

		public IReadOnlyList<InvoiceLineDetailDto> Lines { get; init; } = Array.Empty<InvoiceLineDetailDto>();
	}
}
