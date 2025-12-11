using Microsoft.Extensions.DependencyInjection;
using Service.MappingProfiles;
using ServiceAbstraction;

namespace Service
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection Services)
        {
            // AutoMapper
            Services.AddAutoMapper(config =>
                config.AddProfile(new ProductProfile()),
                typeof(Service.AssemblyReference).Assembly);

            // Register all services needed by ServiceManager
            Services.AddScoped<IProductService, ProductService>();
            Services.AddScoped<IBasketService, BasketService>();
            Services.AddScoped<IAuthenticationService, AuthenticationService>();

            // Register ServiceManager itself
            Services.AddScoped<IServiceManager, ServiceManager>();

            return Services;
        }
    }
}
