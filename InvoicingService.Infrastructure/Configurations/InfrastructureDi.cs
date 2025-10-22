using InvoicingService.Domain.Interfaces.Repository;
using InvoicingService.Domain.Settings;
using InvoicingService.Infrastructure.Context;
using InvoicingService.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace InvoicingService.Infrastructure.Configurations
{
	public static class InfrastructureDi
	{
		public static IServiceCollection AddInfrastructureDi(this IServiceCollection services,
		                                                     IConfiguration configuration)
		{
			services.Configure<ConnectionStrings>(configuration.GetSection("ConnectionStrings"));

			services.AddDbContext<InvoicingDbContext>((serviceProvider, options) =>
			{
				var connectionStrings = serviceProvider.GetRequiredService<IOptions<ConnectionStrings>>().Value;
				options.UseSqlServer(connectionStrings.DefaultConnection,
					sqlOptions => sqlOptions.MigrationsAssembly(typeof(InfrastructureDi).Assembly.FullName));
			});

			// Register Repositories
			services.AddScoped<IClientRepository, ClientRepository>();
			services.AddScoped<IInvoiceRepository, InvoiceRepository>();
			services.AddScoped<IProductRepository, ProductRepository>();

			return services;
		}
	}
}
