using ATM.Application.Interfaces;
using ATM.Infrastructure.Persistence;
using ATM.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace ATM.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, string connectionString)
    {
        services.AddDbContext<AtmDbContext>(options =>
            options.UseSqlite(connectionString));

        services.AddScoped<IAccountRepository, AccountRepository>();

        return services;
    }
}