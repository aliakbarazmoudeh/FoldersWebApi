using AbanPay.Application;
using AbanPay.Infrastructure;
using AbanPay.Web;

var builder = WebApplication.CreateBuilder(args);


// Add services to the container.
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration, builder.Environment);
builder.Services.AddWebServices();

var app = builder.Build();

app.UseCors("AllowLocalhost");

app.UseRateLimiter();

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

app.UseHttpsRedirection();

app.UseStaticFiles();

app.Run();

// TODO - Add Validator For Product Service Commands.
// TODO - Add Logging System To Services.

