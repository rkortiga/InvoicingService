using InvoicingService.Application.Services;
using InvoicingService.Domain.Interfaces.Service;
using Microsoft.Extensions.DependencyInjection;

namespace InvoicingService.Application.Configurations
{
	public static class ApplicationDi
	{
		public static IServiceCollection AddApplicationDi(this IServiceCollection services)
		{
			// Register Services
			services.AddScoped<IClientService, ClientService>();
			services.AddScoped<IInvoiceService, InvoiceService>();
			services.AddScoped<IProductService, ProductService>();

			return services;
		}
	}
}
