using Identity.Api.Data;
using Identity.Api.Dtos;
using Identity.Api.Dtos.ProfilesResponse;
using Identity.Api.Models.Enums;
using Identity.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Controllers
{
    [ApiController]
    [Route("api/admin/tenants")]
    [Authorize(Roles = "Admin")]
    public class AdminTenantsController(AppDbContext context, IProfileService profileService) : ControllerBase
    {
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingTenants(CancellationToken ct)
        {
            var tenants = await context.Tenants
                .AsNoTracking()
                .Where(x => x.Status == TenantStatus.PendingApproval)
                .Select(x => new TenantResponse(
                    x.Id,
                    x.Name,
                    x.Slug,
                    x.OwnerUserId,
                    x.Description,
                    x.BusinessEmail,
                    x.BusinessPhone,
                    x.BusinessAddress,
                    x.LogoUrl,
                    x.Status))
                .ToListAsync(ct);

            return Ok(tenants);
        }

        [HttpPatch("{tenantId:guid}/approve")]
        public async Task<IActionResult> ApproveTenant(Guid tenantId, CancellationToken ct)
        {
            var result = await profileService.ApproveTenantAsync(
                tenantId, ct);

            return Ok(result);
        }

        [HttpPatch("{tenantId:guid}/reject")]
        public async Task<IActionResult> RejectTenant(Guid tenantId, [FromBody] RejectTenantRequest request, CancellationToken ct)
        {
            var result = await profileService.RejectTenantAsync(
                tenantId, request.Reason, ct);

            return Ok(result);
        }
    }

    public sealed record RejectTenantRequest(string Reason);
}
