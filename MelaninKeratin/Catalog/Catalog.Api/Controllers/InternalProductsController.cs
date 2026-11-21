using BuildingBlocks.Contracts.Catalog;
using Catalog.Application.Interfaces.IValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Catalog.Api.Controllers
{
    [ApiController]
    [Route("internal/products")]
    [Authorize(Policy = "InternalService")]
    public sealed class InternalProductsController(ICartProductValidationService validationService) : ControllerBase
    {
        [HttpPost("cart-validation")]
        public async Task<IActionResult> ValidateCartProducts(ValidateCartProductsRequest request, CancellationToken ct)
        {
            var result = await validationService.ValidateAsync(request, ct);

            return Ok(result);
        }
    }
}
