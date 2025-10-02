using Microsoft.Extensions.DependencyInjection;

namespace Playground.Lib
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddPlaygroundLib(this IServiceCollection services)
        {
            services.AddSingleton<Delegates>();

            return services;
        }
    }
}
