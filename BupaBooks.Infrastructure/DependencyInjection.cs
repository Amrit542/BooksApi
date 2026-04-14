
using BupaBooks.Application.Abstractions;
using BupaBooks.Infrastructure.BooksApi;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace BupaBooks.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services)
        {

            services
           .AddOptions<BooksApiOptions>()
           .BindConfiguration(BooksApiOptions.SectionName);

            // Register Infrastructure services here
            services.AddHttpClient<IBookReaderClient, BookReaderClient>((sp, client) =>
            {
                var options = sp.GetRequiredService<IOptions<BooksApiOptions>>().Value;
                client.BaseAddress = options.BaseUrl;
                client.Timeout = TimeSpan.FromSeconds(Math.Clamp(options.TimeoutInSeconds, 1, 300));
            })
                .AddStandardResilienceHandler();

            return services;
        }
    }
}
