namespace Identity.Api.Services.Interfaces
{
    public interface IIdentityEmailService
    {
        Task SendPasswordResetAsync(string email, string resetToken);
    }
}
