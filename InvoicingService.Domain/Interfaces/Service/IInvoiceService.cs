using InvoicingService.Domain.Dto.Invoice;
using InvoicingService.Domain.Dto.InvoiceLine;
using InvoicingService.Domain.Dto.Pagination;

namespace InvoicingService.Domain.Interfaces.Service
{
	public interface IInvoiceService
	{
		Task<PagedResult<InvoiceListItemDto>> GetAllInvoicesAsync(long? clientId,
		                                                          DateOnly? from,
		                                                          DateOnly? to,
		                                                          int page,
		                                                          int pageSize);

		Task<InvoiceDetailDto> GetInvoiceByIdAsync(long id);

		Task<InvoiceDetailDto> GetInvoiceDetailByCodeAsync(string invoiceCode);

		Task<InvoiceDetailDto> CreateInvoiceAsync(CreateInvoiceDto invoice);

		Task UpdateInvoiceHeaderAsync(long id, UpdateInvoiceHeaderDto invoice);

		Task DeleteInvoiceAsync(long id);

		Task<InvoiceDetailDto> CreateInvoiceLineAsync(long id, CreateInvoiceLineDto invoiceLine);

		Task<InvoiceDetailDto> UpdateInvoiceLineAsync(long invoiceId, long lineId, UpdateInvoiceLineDto line);

		Task DeleteInvoiceLineAsync(long invoiceId, long lineId);
	}
}
