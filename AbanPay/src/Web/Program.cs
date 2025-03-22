using AbanPay.Application;
using AbanPay.Infrastructure;
using AbanPay.Web;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddKeyVaultIfConfigured(builder.Configuration);

// Add other layers services and dependencies
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration, builder.Environment);
builder.Services.AddWebServices();

var app = builder.Build();

app.UseCors("AllowAll");

app.UseRouting();

app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller}/{action=Index}/{id?}");

// Add swagger in development mode
app.UseOpenApi();
app.UseSwaggerUi();

if (app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    
    app.UseHsts();
}

// app.UseHttpsRedirection();

app.UseStaticFiles();

app.Run();

// TODO - Orders, Payment, Transaction, Reservation include account(full name)
// TODO - Check for new architect that separate query and query handlers that include Result Pattern
// TODO - Add cancellation token in controllers
// TODO - Add DTO's to the project to avoid cycle references

namespace AbanPay.Web
{
    public partial class Program    
    {
    }
}
