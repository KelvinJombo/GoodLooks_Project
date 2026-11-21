namespace Identity.Api.Dtos.Register
{
    public sealed record UserProfileResponseDto(
    string Id,
    string Email,
    string? FirstName,
    string? LastName);
}
