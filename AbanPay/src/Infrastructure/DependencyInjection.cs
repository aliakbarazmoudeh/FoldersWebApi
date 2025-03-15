using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using AbanPay.Application.Common.Interfaces;
using AbanPay.Infrastructure.Data;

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

        Guard.Against.Null(connectionString, message: "Connection string 'IPayProDatabase' not found.");


        services.AddDbContext<ApplicationDbContext>((sp, options) =>
        {
            options.UseMySql(connectionString,
                ServerVersion.AutoDetect(connectionString));
        });

        services.AddScoped<IApplicationDbContext>(provider => provider.GetRequiredService<ApplicationDbContext>());

        return services;
    }
}
