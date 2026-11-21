using Identity.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Identity.Api.Controllers
{
    [ApiController]
    [Route("api/admin/professionals")]
    [Authorize(Roles = "Admin")]
    public sealed class AdminProfessionalsController(IProfileService profileService) : ControllerBase
    {
        [HttpGet("pending")]
        public async Task<IActionResult> GetPendingProfessionals(CancellationToken ct)
        {
            var result =
                await profileService.GetPendingProfessionalsAsync(ct);

            return Ok(result);
        }

        [HttpPatch("{id:guid}/approve")]
        public async Task<IActionResult> ApproveProfessional(Guid id, CancellationToken ct)
        {
            var result = await profileService.ApproveProfessionalAsync(
                id, ct);

            return Ok(result);
        }
    }
}
