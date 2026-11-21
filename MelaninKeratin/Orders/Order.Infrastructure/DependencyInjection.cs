using BuildingBlocks.Interface;
using Marten;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Order.Application.Interfaces;
using Order.Application.Services;
using Order.Infrastructure.Clients;
using Order.Infrastructure.Data;
using Order.Infrastructure.Repositories;

namespace Order.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructureServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Register infrastructure services here            

            var connectionString = configuration.GetConnectionString("orderDb")
            ?? throw new InvalidOperationException("Order database connection string was not configured.");


            services.AddDbContext<OrderDbContext>(options =>
                    options.UseSqlServer(
                        configuration.GetConnectionString(connectionString)));

            services.AddHttpClient<IProfessionalCalendarClient, ProfessionalCalendarClient>(client => {
                client.BaseAddress = new Uri("https+http://identity-api");
            });

            services.AddHttpClient<IBookingCatalogClient, BookingCatalogClient>(client =>
            {
                client.BaseAddress = new Uri("https+http://catalog-api");
            });

            services.AddHttpClient<ICatalogClient, CatalogClient>(
               client =>
               {
                   client.BaseAddress = new Uri("https+http://catalog-api");
               });

            services.AddHttpClient<IPaymentClient, PaymentClient>(
                client =>
                {
                    client.BaseAddress = new Uri("https+http://payment-api");
                });

            services.AddScoped<IOrderRepository, OrderRepository>();          

            services.AddScoped<IOrderService, OrderService>();
            
            services.AddScoped<IBookingRepository, BookingRepository>();

            services.AddScoped<IBookingService, BookingService>();            

            return services;
        }
    }
}
