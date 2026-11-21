using Identity.Api.Dtos;
using Identity.Api.Dtos.TenantApplication;
using Identity.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Identity.Api.Controllers
{
    [ApiController]
    [Route("api/tenants")]
    [Authorize(Roles = "Professional")]
    public class TenantsController(IProfileService profileService) : ControllerBase
    {
        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User identity was not found.");

        [HttpPost]
        public async Task<IActionResult> CreateTenant(CreateTenantRequest request, CancellationToken ct)
        {
            var result = await profileService.CreateTenantAsync(
                CurrentUserId, request, ct);

            return CreatedAtAction(
                nameof(GetMyTenant),
                new { tenantId = result.Id },
                result);
        }

        [HttpGet("{tenantId:guid}")]
        public async Task<IActionResult> GetMyTenant(Guid tenantId, CancellationToken ct)
        {
            var result = await profileService.GetTenantAsync(CurrentUserId, tenantId, ct);

            return result is null ? NotFound() : Ok(result);
        }

        [HttpPut("{tenantId:guid}")]
        public async Task<IActionResult> UpdateTenant(Guid tenantId, UpdateTenantRequest request, CancellationToken ct)
        {
            var result = await profileService.UpdateTenantAsync(
                CurrentUserId, tenantId, request, ct);

            return Ok(result);
        }
    }
}
