using Identity.Api.Dtos.Profile;
using Identity.Api.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace Identity.Api.Controllers
{
    [ApiController]
    [Route("api/customers")]
    [Authorize]
    public sealed class CustomersController(IProfileService profileService) : ControllerBase
    {
        private string CurrentUserId =>
            User.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? User.FindFirstValue("sub")
            ?? throw new UnauthorizedAccessException();        


        [HttpGet("me")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> GetMyProfile(CancellationToken ct)
        {
            var result = await profileService.GetCustomerProfileAsync(CurrentUserId, ct);

            return Ok(result);
        }

        [HttpPut("me")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> UpdateMyProfile(UpdateCustomerProfileRequest request, CancellationToken ct)
        {
            var result = await profileService.UpdateCustomerProfileAsync(CurrentUserId, request, ct);

            return Ok(result);
        }


        [HttpGet("professional/me")]
        [Authorize(Roles = "Professional")]
        public async Task<IActionResult> GetProfessionalProfile(CancellationToken ct)
        {
            var result = await profileService.GetProfessionalProfileAsync(CurrentUserId, ct);

            return result is null ? NotFound() : Ok(result);
        }


        [HttpPost("professional/me")]
        [Authorize(Roles = "Customer")]
        public async Task<IActionResult> CreateProfessionalProfile(CreateProfessionalProfileRequest request, CancellationToken ct)
        {
            var result = await profileService.CreateProfessionalProfileAsync(CurrentUserId, request, ct);

            return CreatedAtAction(nameof(GetProfessionalProfile), result);
        }
    }
}
