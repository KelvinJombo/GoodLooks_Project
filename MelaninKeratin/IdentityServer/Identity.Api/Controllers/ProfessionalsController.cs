using Identity.Api.Dtos.Profile;
using Identity.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Identity.Api.Controllers
{
    [ApiController]
    [Route("api/professionals")]
    public sealed class ProfessionalsController(IProfileService profileService) : ControllerBase
    {
        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub") ?? throw new UnauthorizedAccessException();

        [HttpPost("onboard")]
        [Authorize]
        public async Task<IActionResult> Onboard(OnboardProfessionalRequest request, CancellationToken ct)
        {
            var result = await profileService.OnboardProfessionalAsync(CurrentUserId, request, ct);

            return Ok(result);
        }

        [HttpGet("me")]
        [Authorize(Roles = "Professional")]
        public async Task<IActionResult> GetMyProfile(CancellationToken ct)
        {
            var result = await profileService.GetProfessionalProfileAsync(CurrentUserId, ct);

            return Ok(result);
        }

        [HttpPut("me")]
        [Authorize(Roles = "Professional")]
        public async Task<IActionResult> UpdateMyProfile(UpdateProfessionalProfileRequest request, CancellationToken ct)
        {
            var result = await profileService.UpdateProfessionalProfileAsync(CurrentUserId, request, ct);

            return Ok(result);
        }

        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<IActionResult> GetPublicProfile(string id, CancellationToken ct)
        {
            var result = await profileService.GetPublicProfessionalProfileAsync(id, ct);

            return Ok(result);
        }

        [HttpPut("me/business")]
        [Authorize(Roles = "Professional")]
        public async Task<IActionResult> UpdateMyBusiness(UpdateBusinessRequest request, CancellationToken ct)
        {
            var result = await profileService.UpdateMyBusinessAsync(CurrentUserId, request, ct);

            return Ok(result);
        }

        [HttpGet("me/status")]
        [Authorize(Roles = "Professional")]
        public async Task<IActionResult> GetMyStatus(CancellationToken ct)
        {
            var result = await profileService.GetProfessionalStatusAsync(CurrentUserId, ct);

            return Ok(result);
        }
    }
}
