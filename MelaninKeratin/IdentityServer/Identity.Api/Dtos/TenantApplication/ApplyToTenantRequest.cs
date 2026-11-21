using Identity.Api.Models.Enums;

namespace Identity.Api.Dtos.TenantApplication
{
    public sealed record ApplyToTenantRequest(Guid TenantId);


    public sealed record TenantApplicationResponse(
    Guid Id,
    Guid TenantId,
    string TenantName,
    string ProfessionalUserId,
    string? FirstName,
    string? LastName,
    string? Email,
    TenantApplicationStatus Status,
    DateTime AppliedAtUtc,
    DateTime? ReviewedAtUtc,
    string? ReviewReason);


    public sealed record RejectTenantApplicationRequest(string Reason);


    public sealed record CreateTenantRequest(
    string Name,
    string Slug,
    string? Description,
    string? BusinessEmail,
    string? BusinessPhone,
    string? BusinessAddress);


    public sealed record UpdateTenantRequest(
    string Name,
    string? Description,
    string? BusinessEmail,
    string? BusinessPhone,
    string? BusinessAddress,
    string? LogoUrl);

}
