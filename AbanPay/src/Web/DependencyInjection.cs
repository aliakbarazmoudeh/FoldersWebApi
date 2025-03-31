using System.Reflection;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.RateLimiting;

namespace AbanPay.Web;

public static class DependencyInjection
{
    public static IServiceCollection AddWebServices(this IServiceCollection services)
    {
        services.AddDatabaseDeveloperPageExceptionFilter();
        
        
        
        services.AddCors(options =>
        {
            options.AddPolicy("AllowAll", builder =>
            {   
                builder
                    .AllowAnyOrigin()
                    .AllowAnyMethod()
                    .AllowAnyHeader();
            });
        });
        
        services.AddRateLimiter(options =>
        {
            options.AddFixedWindowLimiter(policyName: "fixed", rateLimiterOptions =>
            {
                rateLimiterOptions.PermitLimit = 30;
                rateLimiterOptions.Window = TimeSpan.FromMinutes(1); 
                rateLimiterOptions.AutoReplenishment = true;
                rateLimiterOptions.QueueLimit = 0;
            });
        });

        services.AddHttpContextAccessor();
        
        
        

        services.AddExceptionHandler<CustomExceptionHandler>();

        services.AddControllers().AddJsonOptions(options =>
        {
            options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
            
        });
        
        services.AddEndpointsApiExplorer();
        
        services.AddOpenApiDocument();

        return services;
    }
}
