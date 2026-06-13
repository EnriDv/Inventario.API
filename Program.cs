using Inventario.API.Application.Interfaces;
using Inventario.API.Application.Services;
using Inventario.API.Infrastructure.Middleware;
using Inventario.API.Infrastructure.Persistence;
using Inventario.API.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;
using System.Threading.Channels;
using Inventario.API.Application.DTOs;

// Fix Npgsql UTC DateTime issue
AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddOpenApi();

builder.Services.AddDbContext<InventarioDbContext>(options =>
    options.UseNpgsql(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton(Channel.CreateUnbounded<RestockEvent>());
builder.Services.AddSingleton<RestockBroadcaster>();
builder.Services.AddHostedService(sp => sp.GetRequiredService<RestockBroadcaster>());

builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();

builder.Services.AddScoped<ICompanyService, CompanyService>();
builder.Services.AddScoped<ILocationService, LocationService>(); // Returns empty lists - Location entity replaced by Warehouse
builder.Services.AddScoped<ICatalogService, CatalogService>();
builder.Services.AddScoped<IInventoryService, InventoryService>();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowFrontend", policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

var app = builder.Build();
app.UseMiddleware<ErrorHandlingMiddleware>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    
    app.MapScalarApiReference(options =>
    {
        options.WithTitle("Inventario API - ISW-312")
               .WithTheme(ScalarTheme.Mars)
               .WithDefaultHttpClient(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}

app.UseHttpsRedirection();
app.UseSimpleIdempotency();
app.UseCors("AllowFrontend");
app.UseAuthorization();

app.MapControllers();

app.Run();