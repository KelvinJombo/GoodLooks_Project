using Identity.Api.Dtos.Profile;
using Identity.Api.Dtos.ProfilesResponse;
using Identity.Api.Dtos.TenantApplication;

namespace Identity.Api.Services.Interfaces
{
    public interface IProfileService
    {
        Task<CustomerProfileResponse?> GetCustomerProfileAsync(string userId, CancellationToken ct);

        Task<CustomerProfileResponse> UpdateCustomerProfileAsync(string userId, UpdateCustomerProfilePhotoRequest request, CancellationToken ct);

        Task<ProfessionalProfileResponse> CreateProfessionalProfileAsync(string userId, CreateProfessionalProfileRequest request, CancellationToken ct);

        Task<ProfessionalProfileResponse?> GetProfessionalProfileAsync(string userId, CancellationToken ct);

        Task<ProfessionalProfileResponse> UpdateProfessionalProfileAsync(string userId, UpdateProfessionalProfileRequest request, CancellationToken ct);

        Task<TenantResponse> CreateTenantAsync(string ownerUserId, CreateTenantRequest request, CancellationToken ct);

        Task<TenantResponse> UpdateTenantAsync(string ownerUserId, Guid tenantId, UpdateTenantRequest request, CancellationToken ct);

        Task<TenantResponse?> GetTenantAsync(string ownerUserId, Guid tenantId, CancellationToken ct);

        Task<TenantResponse> ApproveTenantAsync(Guid tenantId, CancellationToken ct);

        Task<TenantResponse> RejectTenantAsync(Guid tenantId, string reason, CancellationToken ct);

        Task<TenantApplicationResponse> ApplyToTenantAsync(string professionalUserId, ApplyToTenantRequest request, CancellationToken ct);
        Task<IReadOnlyList<TenantApplicationResponse>> GetMyTenantApplicationsAsync(string professionalUserId, CancellationToken ct);

        //Task<IReadOnlyList<TenantApplicationResponse>> GetPendingTenantApplicationsAsync(string ownerUserId, CancellationToken ct);

        //Task<TenantApplicationResponse> ApproveTenantApplicationAsync(string ownerUserId,Guid applicationId, CancellationToken ct);

        //Task<TenantApplicationResponse> RejectTenantApplicationAsync(string ownerUserId, Guid applicationId, string reason, CancellationToken ct);
               
        Task<CustomerProfilesResponse> UpdateCustomerProfileAsync(string userId, UpdateCustomerProfileRequest request, CancellationToken ct);

        Task<ProfessionalProfilesResponse> OnboardProfessionalAsync(string userId, OnboardProfessionalRequest request, CancellationToken ct);        

        Task<PublicProfessionalProfileResponse> GetPublicProfessionalProfileAsync(string professionalUserId, CancellationToken ct);

        Task<TenantResponse> UpdateMyBusinessAsync(string ownerUserId, UpdateBusinessRequest request, CancellationToken ct);

        Task<ProfessionalStatusResponse> GetProfessionalStatusAsync(string userId, CancellationToken ct);

        Task<IReadOnlyList<PendingProfessionalResponse>> GetPendingProfessionalsAsync(CancellationToken ct);

        Task<ProfessionalProfilesResponse> ApproveProfessionalAsync(Guid tenantId, CancellationToken ct);
    }
}
