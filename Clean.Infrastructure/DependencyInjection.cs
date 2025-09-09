using Clean.Application.Abstractions;
using Clean.Application.Services;
using Clean.Infrastructure.Data;
using Microsoft.Extensions.DependencyInjection;

namespace Clean.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        services.AddTransient<IAppDbContext, AppDbContext>();
        services.AddTransient<IMemberContext, MemberContext>();
        services.AddTransient<ITrainerContext, TrainerContext>();
        services.AddTransient<ISessionContext, SessionContext>();
        
        return services;
    }
}