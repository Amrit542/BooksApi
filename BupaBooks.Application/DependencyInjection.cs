using Microsoft.Extensions.DependencyInjection;

namespace BupaBooks.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Register application services here
            return services;
        }
        public static IServiceCollection AddApp(this IServiceCollection services)
        {
            // Register application services here
            return services;
        }
    }
}
