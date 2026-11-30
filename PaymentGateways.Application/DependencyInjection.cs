using Microsoft.Extensions.DependencyInjection;

namespace PaymentGateways.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            var currentAssembly = typeof(DependencyInjection).Assembly;

            //services.AddMediatR(config => config.RegisterServicesFromAssembly(currentAssembly));

            return services;
        }
    }
}
