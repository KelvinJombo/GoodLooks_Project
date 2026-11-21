using BuildingBlocks.Contracts.Identity;
using Catalog.Domain.Models.Entities;
using Catalog.Infrastructure.Data;
using MassTransit;
using Microsoft.EntityFrameworkCore;

namespace Catalog.Api.Consumers
{
    public sealed class ProfessionalMembershipChangedConsumer(
    CatalogDbContext dbContext)
    : IConsumer<ProfessionalMembershipChangedIntegrationEvent>
    {
        public async Task Consume(
            ConsumeContext<ProfessionalMembershipChangedIntegrationEvent> context)
        {
            var message = context.Message;

            var membership = await dbContext.ProfessionalMemberships
                .FirstOrDefaultAsync(
                    x => x.TenantId == message.TenantId &&
                         x.ProfessionalUserId == message.ProfessionalUserId,
                    context.CancellationToken);

            if (membership is null)
            {
                membership = new ProfessionalMembership
                {
                    TenantId = message.TenantId,
                    ProfessionalUserId = message.ProfessionalUserId,
                    Status = message.MembershipStatus
                };

                dbContext.ProfessionalMemberships.Add(membership);
            }
            else
            {
                membership.Status = message.MembershipStatus;
            }

            await dbContext.SaveChangesAsync(context.CancellationToken);
        }
    }
}
