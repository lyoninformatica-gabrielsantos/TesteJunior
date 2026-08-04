using Microsoft.Extensions.DependencyInjection;

namespace TesteJunior.Application.Configuration;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = TesteJunior.Application.AssemblyReference.Assembly;

        services.AddMediatR(config => config.RegisterServicesFromAssembly(assembly));

        return services;
    }
}
