using Identity.Api.Models.Enums;

namespace Identity.Api.Dtos.Profile
{
    public sealed record OnboardProfessionalRequest(
    string ProfessionalTitle,
    string TimeZoneId,
    string BusinessName,
    string BusinessSlug,
    string? Biography,
    string? BusinessDescription,
    string? BusinessEmail,
    string? BusinessPhone,
    string? BusinessAddress);

    public sealed record UpdateCustomerProfileRequest(
        string? FirstName,
        string? LastName,
        string? PhoneNumber,
        string? Address,
        string? ProfilePhotoUrl);

    public sealed record UpdateProfessionalProfileRequest(
        string? FirstName,  
        string? LastName,
        string ProfessionalTitle,
        string? Biography,
        string? ProfilePhotoUrl,
        string TimeZoneId);

    public sealed record UpdateBusinessRequest(
        string Name,
        string? Description,
        string? BusinessEmail,
        string? BusinessPhone,
        string? BusinessAddress,
        string? LogoUrl);


    public sealed record UpdateCustomerProfilePhotoRequest(
    string? ProfilePhotoUrl);

    public sealed record CreateProfessionalProfileRequest(
    string ProfessionalTitle,
    string TimeZoneId);

}
