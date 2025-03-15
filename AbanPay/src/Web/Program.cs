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
// TODO - Add validation for string types in create and update operations for Bank and Product
// TODO - Add Class Mapper

namespace AbanPay.Web
{
    public partial class Program
    {
    }
}
