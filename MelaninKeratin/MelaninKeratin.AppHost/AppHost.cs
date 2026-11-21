
using Projects;

var builder = DistributedApplication.CreateBuilder(args);

// PostgreSQL server
var postgresServer = builder.AddPostgres("postgres-server");

// PostgreSQL databases
var identityDb = postgresServer.AddDatabase("identitydb");
var cartDb = postgresServer.AddDatabase("cartdb");
var catalogDb = postgresServer.AddDatabase("catalogdb");
var paymentDb = postgresServer.AddDatabase("paymentdb");

// SQL Server and Order database
var sqlServer = builder.AddSqlServer("sqlserver");
var orderDb = sqlServer.AddDatabase("orderdb");

// RabbitMQ
var messaging = builder.AddRabbitMQ("messaging");

// ------------------------------------
// Register microservices
// ------------------------------------

// Payment.Api
var paymentApi = builder.AddProject<Projects.Payment_Api>("payment-api")
    .WithReference(paymentDb)
    .WithReference(messaging)
    .WaitFor(paymentDb)
    .WaitFor(messaging);

// Catalog.Api
var catalogApi = builder.AddProject<Projects.Catalog_Api>("catalog-api")
    .WithReference(catalogDb)
    .WithReference(messaging)
    .WaitFor(catalogDb)
    .WaitFor(messaging);

// Identity.Api
var identityApi = builder.AddProject<Projects.Identity_Api>("identity-api")
    .WithReference(identityDb)
    .WithReference(messaging)
    .WaitFor(identityDb)
    .WaitFor(messaging);

// Order.Api
var orderApi = builder.AddProject<Projects.Order_Api>("order-api")
    .WithReference(orderDb)
    .WithReference(catalogApi)
    .WithReference(paymentApi)
    .WithReference(messaging)
    .WaitFor(orderDb)
    .WaitFor(catalogApi)
    .WaitFor(paymentApi)
    .WaitFor(messaging);

// Cart.Api
var cartApi = builder.AddProject<Projects.Cart_Api>("cart-api")
    .WithReference(cartDb)
    .WithReference(catalogApi)
    .WithReference(orderApi)
    .WithReference(messaging)
    .WaitFor(cartDb)
    .WaitFor(catalogApi)
    .WaitFor(orderApi)
    .WaitFor(messaging);

builder.Build().Run();
