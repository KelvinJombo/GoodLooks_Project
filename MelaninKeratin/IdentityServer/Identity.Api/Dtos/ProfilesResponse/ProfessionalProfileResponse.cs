using Identity.Api.Models.Enums;

namespace Identity.Api.Dtos.ProfilesResponse
{
    public sealed record CustomerProfileResponse(
     string UserId,
     string? FirstName,
     string? LastName,
     string? Email,
     string? PhoneNumber,
     string? ProfilePhotoUrl);

    public sealed record CustomerProfilesResponse(
        string UserId,
        string? FirstName,
        string? LastName,
        string? Email,
        string? PhoneNumber,
        string? Address,
        string? ProfilePhotoUrl);


    public sealed record ProfessionalProfileResponse(
        string UserId,
        string? FirstName,
        string? LastName,
        string ProfessionalTitle,
        string? Biography,
        string? ProfilePhotoUrl,
        string TimeZoneId,
        Guid? TenantId);

   
    public sealed record ProfessionalProfilesResponse(
        string UserId,
        string? FirstName,
        string? LastName,
        string? Email,
        string ProfessionalTitle,
        string? Biography,
        string? ProfilePhotoUrl,
        string TimeZoneId,
        Guid? TenantId,
        string? BusinessName,
        TenantStatus? BusinessStatus);

    public sealed record ProfessionalStatusResponse(
        string ProfessionalUserId,
        string ProfessionalTitle,
        bool ProfileCreated,
        Guid? TenantId,
        string? BusinessName,
        TenantStatus? ApprovalStatus,
        string? RejectionReason);

    public sealed record PendingProfessionalResponse(
        Guid TenantId,
        string BusinessName,
        string BusinessSlug,
        string OwnerUserId,
        string? FirstName,
        string? LastName,
        string? Email,
        string ProfessionalTitle,
        DateTime CreatedAtUtc);


    public sealed record TenantResponse(
       Guid Id,
       string Name,
       string Slug,
       string OwnerUserId,
       string? Description,
       string? BusinessEmail,
       string? BusinessPhone,
       string? BusinessAddress,
       string? LogoUrl,
       TenantStatus Status);


    //Public 

    public sealed record PublicProfessionalProfileResponse(
    string UserId,
    string? FirstName,
    string? LastName,
    string ProfessionalTitle,
    string? Biography,
    string? ProfilePhotoUrl,
    string BusinessName,
    string? BusinessDescription,
    string? BusinessLogoUrl);
}





