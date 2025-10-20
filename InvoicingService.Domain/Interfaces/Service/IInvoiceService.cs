using InvoicingService.Domain.Dto.Invoice;
using InvoicingService.Domain.Entities;

namespace InvoicingService.Domain.Interfaces.Service
{
	public interface IInvoiceService
	{
		Task<IEnumerable<Invoice>> GetAllInvoiceAsync();

		Task<Invoice> GetInvoiceByIdAsync(int id);

		Task<Invoice> CreateInvoiceAsync(InvoiceDto invoice);

		Task<Invoice> UpdateInvoiceAsync(InvoiceDto invoice, int id);

		Task DeleteInvoiceAsync(int id);
	}
}
