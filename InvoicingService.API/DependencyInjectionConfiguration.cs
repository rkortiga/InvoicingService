using InvoicingService.Application.Configurations;
using InvoicingService.Domain.Configurations;
using InvoicingService.Infrastructure.Configurations;

namespace InvoicingService
{
	public static class DependencyInjectionConfiguration
	{
		public static IServiceCollection AddApiDi(this IServiceCollection services, IConfiguration configuration)
		{
			services.AddApplicationDi();
			services.AddDomainDi();
			services.AddInfrastructureDi(configuration);
			return services;
		}
	}
}
