using Microsoft.Extensions.DependencyInjection;

namespace InvoicingService.Domain.Configurations
{
	public static class DomainDi
	{
		public static IServiceCollection AddDomainDi(this IServiceCollection services)
		{
			return services;
		}
	}
}
