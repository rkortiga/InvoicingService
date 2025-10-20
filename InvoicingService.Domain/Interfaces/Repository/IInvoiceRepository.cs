using InvoicingService.Domain.Entities;

namespace InvoicingService.Domain.Interfaces.Repository
{
	public interface IInvoiceRepository
	{
		Task<IEnumerable<Invoice>> GetAllInvoiceAsync();

		Task<Invoice> GetInvoiceByIdAsync(int id);

		Task<Invoice> CreateInvoiceAsync(Invoice invoice);

		Task<Invoice> UpdateInvoiceAsync(Invoice invoice);

		Task DeleteInvoiceAsync(int id);
	}
}
