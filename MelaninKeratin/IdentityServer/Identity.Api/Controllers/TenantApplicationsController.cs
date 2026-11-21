using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Api.Controllers
{
    using Identity.Api.Dtos.TenantApplication;
    using Identity.Api.Services.Interfaces;
    using Microsoft.AspNetCore.Authorization;
    using Microsoft.AspNetCore.Mvc;
    using System.Security.Claims;

    [ApiController]
    [Route("api/tenant-applications")]
    [Authorize]
    public class TenantApplicationsController(IProfileService profileService) : ControllerBase
    {
        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException("User identity was not found.");

        // A professional applies to join a business.
        [HttpPost]
        [Authorize(Roles = "Professional")]
        public async Task<IActionResult> ApplyToTenant(ApplyToTenantRequest request, CancellationToken ct)
        {
            var result = await profileService.ApplyToTenantAsync(CurrentUserId, request, ct);

            return CreatedAtAction(nameof(GetMyApplications), result);
        }

        // A professional can view their own applications.
        [HttpGet("my-applications")]
        [Authorize(Roles = "Professional")]
        public async Task<IActionResult> GetMyApplications(CancellationToken ct)
        {
            var result = await profileService.GetMyTenantApplicationsAsync(CurrentUserId, ct);

            return Ok(result);
        }

        // Tenant owner retrieves applications awaiting approval.
        //[HttpGet("pending")]
        //[Authorize(Roles = "Professional")]
        //public async Task<IActionResult> GetPendingApplications(CancellationToken ct)
        //{
        //    var result = await profileService.GetPendingTenantApplicationsAsync(CurrentUserId, ct);

        //    return Ok(result);
        //}

        //// Tenant owner approves an applicant.
        //[HttpPatch("{applicationId:guid}/approve")]
        //[Authorize(Roles = "Professional")]
        //public async Task<IActionResult> ApproveApplication(Guid applicationId, CancellationToken ct)
        //{
        //    var result =
        //        await profileService.ApproveTenantApplicationAsync(CurrentUserId, applicationId, ct);

        //    return Ok(result);
        //}

        //// Tenant owner rejects an applicant.
        //[HttpPatch("{applicationId:guid}/reject")]
        //[Authorize(Roles = "Professional")]
        //public async Task<IActionResult> RejectApplication(Guid applicationId, RejectTenantApplicationRequest request, CancellationToken ct)
        //{
        //    var result = await profileService.RejectTenantApplicationAsync(CurrentUserId, applicationId, request.Reason, ct);

        //    return Ok(result);
        //}
    }
}
