using InvoicingService.Domain.Dto.Pagination;
using InvoicingService.Domain.Entities;

namespace InvoicingService.Domain.Interfaces.Repository
{
	public interface IInvoiceRepository
	{
		Task<PagedResult<Invoice>> GetAllInvoicesAsync(long? clientId,
		                                                          DateOnly? from,
		                                                          DateOnly? to,
		                                                          int page,
		                                                          int pageSize);

		Task<Invoice?> GetInvoiceByIdAsync(long id);

		Task<Invoice?> GetInvoiceByCodeAsync(string code);

		Task<bool> InvoiceCodeExistsAsync(string code, long? excludingId = null);

		Task<Invoice> CreateInvoiceAsync(Invoice invoice);

		Task<Invoice> UpdateInvoiceAsync(Invoice invoice);

		Task<bool> DeleteInvoiceAsync(long id);

		Task<InvoiceLine?> GetInvoiceLineAsync(long invoiceId, long lineId);

		Task<InvoiceLine> CreateInvoiceLineAsync(InvoiceLine line);

		Task<InvoiceLine> UpdateInvoiceLineAsync(InvoiceLine line);

		Task<bool> DeleteInvoiceLineAsync(long invoiceId, long lineId);
	}
}
