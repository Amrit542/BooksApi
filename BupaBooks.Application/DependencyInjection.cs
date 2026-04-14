using BupaBooks.Application.Abstractions;
using BupaBooks.Application.Services;
using Microsoft.Extensions.DependencyInjection;

namespace BupaBooks.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            // Register application services here 
            services.AddSingleton<IBookGroupingService, BookGroupingService>();
            services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly));
            return services;
        }
    }
}
