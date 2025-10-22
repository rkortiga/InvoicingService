using InvoicingService.Domain.Dto.InvoiceLine;
using InvoicingService.Domain.Exceptions;

namespace InvoicingService.Application.Helpers
{
	public static class InvoiceHelper
	{
		public static void GuardDates(DateOnly invoiceDate, DateOnly? dueDate)
		{
			if (dueDate.HasValue && dueDate.Value < invoiceDate)
			{
				throw new ArgumentException("DueDate must be ≥ InvoiceDate.", nameof(dueDate));
			}
		}

		public static void GuardLines(IEnumerable<CreateInvoiceLineDto> lines)
		{
			if (lines is null || !lines.Any())
			{
				throw new ArgumentException("Invoice must have at least one line.", nameof(lines));
			}
			foreach (var l in lines)
			{
				if (l.ProductId <= 0) throw new ArgumentException("productId is required.", nameof(l.ProductId));
				if (l.Quantity <= 0)
				{
					throw new ArgumentException("quantity must be > 0.", nameof(l.Quantity));
				}
				if (l.UnitPrice < 0) throw new ArgumentException("unitPrice cannot be negative.", nameof(l.UnitPrice));
			}

			var provided = lines.Where(l => l.LineNumber.HasValue).Select(l => l.LineNumber!.Value);
			if (provided.Count() != provided.Distinct().Count())
			{
				throw new ConflictException("Duplicate line numbers are not allowed.");
			}
		}
	}
}
