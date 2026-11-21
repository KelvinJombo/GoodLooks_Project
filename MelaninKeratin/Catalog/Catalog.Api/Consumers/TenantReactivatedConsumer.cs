using BuildingBlocks.Contracts.Identity;
using Catalog.Infrastructure.Data;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Consumers
{
    public sealed class TenantReactivatedConsumer(CatalogDbContext dbContext, ILogger<TenantReactivatedConsumer> logger)
     : IConsumer<TenantReactivatedIntegrationEvent>
    {
        public async Task Consume(ConsumeContext<TenantReactivatedIntegrationEvent> context)
        {
            var message = context.Message;

            var tenant = await dbContext.TenantProfiles.FirstOrDefaultAsync(x => x.TenantId == message.TenantId, context.CancellationToken);

            if (tenant is null)
            {
                logger.LogWarning(
                    "Cannot reactivate tenant {TenantId}: local projection not found.",
                    message.TenantId);

                return;
            }

            tenant.IsActive = true;
            tenant.UpdatedAtUtc = message.ReactivatedAtUtc;

            await dbContext.SaveChangesAsync(
                context.CancellationToken);

            logger.LogInformation(
                "Tenant {TenantId} was reactivated in Catalog.Api.",
                message.TenantId);
        }
    }
}
