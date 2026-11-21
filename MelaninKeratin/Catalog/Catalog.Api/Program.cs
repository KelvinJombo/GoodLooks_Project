using BuildingBlocks.Authentication;
using Catalog.Api.Consumers;
using Catalog.Application.Interfaces.IGenericRepository;
using Catalog.Application.Interfaces.IService;
using Catalog.Application.Interfaces.IValidation;
using Catalog.Application.ServicesImplementations;
using Catalog.Application.ServicesImplementations.Validation;
using Catalog.Application.Validators;
using Catalog.Domain.Models.Entities;
using Catalog.Infrastructure.Data;
using Catalog.Infrastructure.Repository.GenericRepository;
using FluentValidation;
using MassTransit;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddValidatorsFromAssemblyContaining<CreateProductDtoValidator>();
builder.Services.AddServiceDiscovery();
var connectionString =
    builder.Configuration.GetConnectionString("CatalogDb") ?? throw new InvalidOperationException(
        "Connection string 'CatalogDb' was not found.");


builder.Services.AddDbContext<CatalogDbContext>(options =>
    options.UseNpgsql(connectionString));


var rabbitMqConnection =
    builder.Configuration.GetConnectionString("messaging")
    ?? throw new InvalidOperationException(
        "RabbitMQ connection string 'messaging' was not configured.");

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<TenantApprovedConsumer>();
    x.AddConsumer<TenantSuspendedConsumer>();
    x.AddConsumer<TenantReactivatedConsumer>();
    x.AddConsumer<ProfessionalMembershipChangedConsumer>();

    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host(
            builder.Configuration.GetConnectionString("messaging"));

        cfg.UseMessageRetry(r =>
        {
            r.Exponential(
                retryLimit: 3,
                minInterval: TimeSpan.FromSeconds(1),
                maxInterval: TimeSpan.FromSeconds(10),
                intervalDelta: TimeSpan.FromSeconds(2));
        });

        cfg.ConfigureEndpoints(context);
    });
});

builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ApiScope", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("scope", "mk-claim");
    });
});

builder.Services.AddScoped<ICartProductValidationService, CartProductValidationService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<IServiService, ServiService>();
builder.Services.AddScoped<ICartProductValidationService, CartProductValidationService>();
builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

builder.Services.AddScoped(typeof(ICloudinaryServices<>), typeof(CloudinaryServices<>));
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

app.MapDefaultEndpoints();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
