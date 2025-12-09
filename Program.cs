using System.Text;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SoapCore;
using BillingService.Data;
using BillingService.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<BillingDbContext>(options =>
    options.UseSqlite("Data Source=billing.db"));

builder.Services.AddScoped<IBillingService, BillingServiceImpl>();
builder.Services.AddSoapCore();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<BillingDbContext>();
    db.Database.EnsureCreated();
}

app.UseRouting();

app.UseEndpoints(endpoints =>
{
    endpoints.UseSoapEndpoint<IBillingService>(
        "/BillingService.asmx", 
        new SoapEncoderOptions 
        { 
            WriteEncoding = Encoding.UTF8 
        },
        SoapSerializer.XmlSerializer
    );
});

app.MapGet("/health", () => Results.Ok(new { status = "UP", service = "billing-service" }));

app.Run("http://localhost:8085");