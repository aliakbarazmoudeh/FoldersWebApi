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


// Todo: Add CRUD Operation for Profile Services 

// Todo: Ask, when we delete order, what kind of records from related tables also should remove.

// Todo: Add Wallet Controller for Updating and Deleting Order and Transaction Services. 

// TODO: you have added todo model and related files in other layers,
//  dont forget to clean up the messed up.
