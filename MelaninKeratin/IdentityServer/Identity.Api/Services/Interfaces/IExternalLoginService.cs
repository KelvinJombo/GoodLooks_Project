using Identity.Api.Dtos.Logins;
using Microsoft.AspNetCore.Identity;

namespace Identity.Api.Services.Interfaces
{
    public interface IExternalLoginService
    {
        Task<ExternalLoginResult> CompleteAsync(
            ExternalLoginInfo externalLoginInfo);
    }
}
