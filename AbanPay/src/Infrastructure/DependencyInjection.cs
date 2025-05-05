using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using AbanPay.Application.Common.Interfaces;
using AbanPay.Infrastructure.Data;
using AbanPay.Infrastructure.Data.Repository;

namespace AbanPay.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructureServices(this IServiceCollection services,
        IConfiguration configuration, IHostEnvironment environment)
    {
        string connectionStringKey = environment.IsDevelopment()
            ? "IPayProDevelopmentDatabase"
            : "IPayProductionProDatabase";

        string connectionString = configuration.GetConnectionString(connectionStringKey)!;

        Guard.Against.Null(connectionString, message: $"Connection string ${connectionStringKey} not found.");


        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.UseMySql(connectionString,
                ServerVersion.AutoDetect(connectionString));
        });

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());
        services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

        services.AddScoped<IAccountsRepository>(provider => provider.GetRequiredService<AccountRepository>());
        services.AddScoped<IReservationRepository>(provider => provider.GetRequiredService<ReservationRepository>());
        services.AddScoped<IOrderRepository>(provider => provider.GetRequiredService<OrderRepository>());
        services.AddScoped<IStockRepository>(provider => provider.GetRequiredService<StockRepository>());
        
        Assembly assembly = Assembly.GetExecutingAssembly();
        foreach (var type in assembly.GetTypes()
                     .Where(t => t.IsClass && !t.IsAbstract && t.BaseType != null 
                                 && t.BaseType.IsGenericType
                                 && t.BaseType.GetGenericTypeDefinition() == typeof(GenericRepository<>)))
        {
            services.AddScoped(type);
        }

        return services;
    }
}
