using AbanPay.Application;
using AbanPay.Infrastructure;
using AbanPay.Web;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration, builder.Environment);
builder.Services.AddWebServices();

var app = builder.Build();


app.UseCors("AllowAll");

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
    app.UseHsts();
}

app.UseExceptionHandler("/api/error");

app.UseHttpsRedirection();

app.UseStaticFiles();

app.Run();

// TODO: sync the project with the new schema.

// TODO: you have added todo model and related files in other layers, dont forget to clean up the messed up. /done/

// Todo: item(order), type(transaction, cash), method(payment)
