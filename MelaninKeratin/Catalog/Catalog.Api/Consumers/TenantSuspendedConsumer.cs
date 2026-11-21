using BuildingBlocks.Contracts.Identity;
using Catalog.Infrastructure.Data;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Consumers
{
    public sealed class TenantSuspendedConsumer(CatalogDbContext dbContext, ILogger<TenantSuspendedConsumer> logger)
        : IConsumer<TenantSuspendedIntegrationEvent>
    {
        public async Task Consume(ConsumeContext<TenantSuspendedIntegrationEvent> context)
        {
            var message = context.Message;

            var tenant = await dbContext.TenantProfiles.FirstOrDefaultAsync( x => x.TenantId == message.TenantId,
                    context.CancellationToken);

            if (tenant is null)
            {
                logger.LogWarning(
                    "Tenant {TenantId} was not found in Catalog.Api. " +
                    "The suspension event cannot update its local projection.",
                    message.TenantId);

                return;
            }

            tenant.IsActive = false;
            tenant.UpdatedAtUtc = message.SuspendedAtUtc;

            await dbContext.SaveChangesAsync(context.CancellationToken);

            logger.LogInformation("Tenant {TenantId} was suspended in Catalog.Api. Reason: {Reason}",
                message.TenantId,
                message.Reason);
        }
    }
}
