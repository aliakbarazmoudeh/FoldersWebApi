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


// Todo:
//  1 [X] Check For possibility of Reservation Creation. 
//  2 [] Get Stock Information's and apply it on the Order model,
//  3 [] Apply Discount if Exist
//  4 [] Save All Changes Async.


// Todo: item(order), type(transaction, cash), method(payment)
