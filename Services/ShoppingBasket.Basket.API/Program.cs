using MediatR;
using Microsoft.Extensions.Logging;
using ShoppingBasket.Basket.API.Application.Handlers;
using ShoppingBasket.Basket.API.Domain.Repositories;
using ShoppingBasket.Basket.API.Infrastructure.Repositories;
using ShoppingBasket.Basket.API.HealthChecks;
using ShoppingBasket.Shared.Infrastructure.Extensions;
using ShoppingBasket.Shared.Domain.Repositories;
using ShoppingBasket.Shared.Infrastructure.Repositories;
using ShoppingBasket.Shared.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
    {
        Title = "Basket Service API",
        Version = "v1",
        Description = "API for managing shopping baskets"
    });
});

// Add MediatR
builder.Services.AddMediatR(cfg => cfg.RegisterServicesFromAssembly(typeof(CreateBasketCommandHandler).Assembly));

// Add repositories
builder.Services.AddScoped<IBasketRepository, InMemoryBasketRepository>();
builder.Services.AddScoped<IOutboxRepository, OutboxRepository>();

// Register outbox processor background service
builder.Services.AddHostedService<OutboxProcessorService>();

// Add health checks
builder.Services.AddHealthChecks()
    .AddCheck<BasketHealthCheck>("basket-service", tags: new[] { "basket", "ready", "live" });

// Add HTTP clients with Polly resilience policies
builder.Services.AddHttpClient("ProductService", client =>
{
    client.BaseAddress = new Uri("http://localhost:5002/");
    client.DefaultRequestHeaders.Add("User-Agent", "BasketService/1.0");
})
.AddResiliencePolicies(builder.Services.BuildServiceProvider().GetRequiredService<ILogger<Program>>());

builder.Services.AddHttpClient("DiscountService", client =>
{
    client.BaseAddress = new Uri("http://localhost:5003/");
    client.DefaultRequestHeaders.Add("User-Agent", "BasketService/1.0");
})
.AddResiliencePolicies(builder.Services.BuildServiceProvider().GetRequiredService<ILogger<Program>>());

var app = builder.Build();

// Configure the HTTP request pipeline
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();

// Map health check endpoints
app.MapHealthChecks("/health", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    ResponseWriter = async (context, report) =>
    {
        context.Response.ContentType = "application/json";
        var result = System.Text.Json.JsonSerializer.Serialize(new
        {
            status = report.Status.ToString(),
            checks = report.Entries.Select(entry => new
            {
                name = entry.Key,
                status = entry.Value.Status.ToString(),
                description = entry.Value.Description,
                duration = entry.Value.Duration.TotalMilliseconds,
                data = entry.Value.Data
            }),
            totalDuration = report.TotalDuration.TotalMilliseconds
        });
        await context.Response.WriteAsync(result);
    }
});

app.MapHealthChecks("/health/ready", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("ready")
});

app.MapHealthChecks("/health/live", new Microsoft.AspNetCore.Diagnostics.HealthChecks.HealthCheckOptions
{
    Predicate = check => check.Tags.Contains("live")
});

app.MapControllers();

app.Run();
