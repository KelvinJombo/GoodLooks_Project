using BuildingBlocks.Contracts.Identity;
using Catalog.Domain.Models.Entities;
using Catalog.Infrastructure.Data;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Consumers
{
    public sealed class TenantApprovedConsumer(CatalogDbContext context, ILogger<TenantApprovedConsumer> logger)
     : IConsumer<TenantApprovedIntegrationEvent>
    {
        public async Task Consume(
            ConsumeContext<TenantApprovedIntegrationEvent> contextMessage)
        {
            var message = contextMessage.Message;

            var tenant = await context.TenantProfiles.FirstOrDefaultAsync(x => x.TenantId == message.TenantId, contextMessage.CancellationToken);

            if (tenant is null)
            {
                tenant = new TenantProfile
                {
                    TenantId = message.TenantId,
                    OwnerUserId = message.OwnerUserId,
                    Name = message.TenantName,
                    Slug = message.Slug,
                    IsActive = true
                };

                await context.TenantProfiles.AddAsync(
                    tenant,
                    contextMessage.CancellationToken);
            }
            else
            {
                tenant.IsActive = true;
                tenant.Name = message.TenantName;
                tenant.Slug = message.Slug;
            }

            await context.SaveChangesAsync(
                contextMessage.CancellationToken);

            logger.LogInformation(
                "Tenant {TenantId} was activated in Catalog.Api",
                message.TenantId);
        }
    }
}
