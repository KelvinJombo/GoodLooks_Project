using BuildingBlocks.Authentication;
using Cart.Api.Behaviours;
using Cart.Api.Clients;
using Cart.Api.Consumer;
using Cart.Api.Data;
using Cart.Api.Models;
using Carter;
using Marten;
using MassTransit;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddCarter();

var assembly = typeof(Program).Assembly;

var rabbitMqConnection = builder.Configuration.GetConnectionString("messaging")
    ?? throw new InvalidOperationException(
        "RabbitMQ connection string 'messaging' was not configured.");

builder.Services.AddMassTransit(x =>
{
    x.AddConsumer<ProductUpdatedConsumer>();
    x.AddConsumer<ProductDeactivatedConsumer>();
    x.AddConsumer<ProductStockChangedConsumer>();
    x.AddConsumer<OrderPaidConsumer>();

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


builder.Services.AddHttpContextAccessor();

builder.Services.AddTransient<ForwardUserTokenHandler>();

builder.Services.AddHttpClient<IOrderClient, OrderClient>(
    client =>
    {
        client.BaseAddress = new Uri("https+http://order-api");
    })
    .AddHttpMessageHandler<ForwardUserTokenHandler>();


builder.Services.AddHttpClient<ICatalogClient, CatalogClient>(
    client =>
    {
        client.BaseAddress = new Uri("https+http://catalog-api");
    });

builder.Services.AddHttpClient<IOrderClient, OrderClient>(
    client =>
    {
        client.BaseAddress = new Uri("https+http://order-api");
    });


builder.Services.AddJwtAuthentication(builder.Configuration);

builder.Services.AddMediatR(config =>
{
    config.RegisterServicesFromAssembly(assembly);
    config.AddOpenBehavior(typeof(ValidationBehavior<,>));
    config.AddOpenBehavior(typeof(LoggingBehavior<,>));
});

//builder.Services.AddValidatorsFromAssembly(assembly);

builder.Services.AddMarten(opts =>
{
    opts.Connection(builder.Configuration.GetConnectionString("cartdb")!);
    opts.Schema.For<ShopCart>().Identity(x => x.UserName);
}).UseLightweightSessions();

builder.Services.AddScoped<ICartRepository, CartRepository>();


builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("ApiScope", policy =>
    {
        policy.RequireAuthenticatedUser();
        policy.RequireClaim("scope", "mk-claim");
    });
});



var app = builder.Build();

app.MapCarter();
app.MapDefaultEndpoints();

app.MapGet("/", () => "Hello World!");

app.Run();
