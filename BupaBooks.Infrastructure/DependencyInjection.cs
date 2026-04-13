
using Microsoft.Extensions.DependencyInjection;

namespace BupaBooks.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {
            // Register Infrastructure services here
            return services;
        }
    }
}
