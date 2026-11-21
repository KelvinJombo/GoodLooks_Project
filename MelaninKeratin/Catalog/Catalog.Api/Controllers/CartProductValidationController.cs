using BuildingBlocks.Contracts.Catalog;
using Catalog.Application.Interfaces.IValidation;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.Api.Controllers
{
    [ApiController]
    [Route("api/cart-products")]
    public class CartProductValidationController : ControllerBase
    {
        private readonly ICartProductValidationService _validationService;

        public CartProductValidationController(
            ICartProductValidationService validationService)
        {
            _validationService = validationService;
        }

        [HttpPost("validate")]
        public async Task<IActionResult> Validate([FromBody] ValidateCartProductsRequest request, CancellationToken ct)
        {
            var result = await _validationService.ValidateAsync(request, ct);

            if (!result.Succeeded)
            {
                return Problem(
                    title: "Cart product validation failed",
                    detail: result.Message,
                    statusCode: result.StatusCode,
                    extensions: new Dictionary<string, object?>
                    {
                        ["errors"] = result.Errors
                    });
            }

            return Ok(result.Data);

            
        }
    }
}
