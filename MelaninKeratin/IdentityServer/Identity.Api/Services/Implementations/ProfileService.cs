using BuildingBlocks.Contracts.Identity;
using Identity.Api.Data;
using Identity.Api.Dtos.Profile;
using Identity.Api.Dtos.ProfilesResponse;
using Identity.Api.Dtos.TenantApplication;
using Identity.Api.Models.Entities;
using Identity.Api.Models.Enums;
using Identity.Api.Services.Interfaces;
using MassTransit;
using MassTransit.Internals.ImTools;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Identity.Api.Services.Implementations
{
    public sealed class ProfileService(AppDbContext context, UserManager<User> userManager, IPublishEndpoint publishEndpoint) : IProfileService
    {
        public async Task<CustomerProfileResponse?> GetCustomerProfileAsync(string userId, CancellationToken ct)
        {
            var user = await userManager.FindByIdAsync(userId);

            if (user is null)
                return null;

            var profile = await context.CustomerProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserId == userId, ct);

            if (profile is null)
                return null;

            return new CustomerProfileResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                user.PhoneNumber,
                profile.ProfilePhotoUrl);
        }

        public async Task<CustomerProfileResponse> UpdateCustomerProfileAsync(string userId, UpdateCustomerProfilePhotoRequest request, CancellationToken ct)
        {
            var user = await userManager.FindByIdAsync(userId)
                ?? throw new KeyNotFoundException("User not found.");

            var profile = await context.CustomerProfiles
                .FirstOrDefaultAsync(x => x.UserId == userId, ct);

            if (profile is null)
            {
                profile = new CustomerProfile(userId);
                await context.CustomerProfiles.AddAsync(profile, ct);
            }

            profile.UpdateProfile(request.ProfilePhotoUrl);

            await context.SaveChangesAsync(ct);

            return new CustomerProfileResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                user.PhoneNumber,
                profile.ProfilePhotoUrl);
        }

        public async Task<ProfessionalProfileResponse> CreateProfessionalProfileAsync(string userId, CreateProfessionalProfileRequest request, CancellationToken ct)
        {
            var user = await userManager.FindByIdAsync(userId)
                ?? throw new KeyNotFoundException("User not found.");

            var existingProfile = await context.ProfessionalProfiles
                .AnyAsync(x => x.UserId == userId, ct);

            if (existingProfile)
                throw new InvalidOperationException(
                    "A professional profile already exists.");

            // Validate timezone.
            TimeZoneInfo.FindSystemTimeZoneById(request.TimeZoneId);

            var profile = new ProfessionalProfile(
                userId,
                request.ProfessionalTitle,
                request.TimeZoneId);

            await context.ProfessionalProfiles.AddAsync(profile, ct);

            // Grant the Professional role only after profile creation succeeds.
            if (!await userManager.IsInRoleAsync(user, "Professional"))
            {
                var roleResult = await userManager.AddToRoleAsync(
                    user, "Professional");

                if (!roleResult.Succeeded)
                    throw new InvalidOperationException(
                        string.Join("; ",
                            roleResult.Errors.Select(x => x.Description)));
            }

            await context.SaveChangesAsync(ct);

            return new ProfessionalProfileResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                profile.ProfessionalTitle,
                profile.Biography,
                profile.ProfilePhotoUrl,
                profile.TimeZoneId,
                profile.TenantId);
        }

        public async Task<ProfessionalProfileResponse?> GetProfessionalProfileAsync(string userId, CancellationToken ct)
        {
            var user = await userManager.FindByIdAsync(userId);

            if (user is null)
                return null;

            var profile = await context.ProfessionalProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserId == userId, ct);

            if (profile is null)
                return null;

            return new ProfessionalProfileResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                profile.ProfessionalTitle,
                profile.Biography,
                profile.ProfilePhotoUrl,
                profile.TimeZoneId,
                profile.TenantId);
        }

        

        public async Task<TenantResponse> CreateTenantAsync(string ownerUserId, CreateTenantRequest request, CancellationToken ct)
        {
            var user = await userManager.FindByIdAsync(ownerUserId)
                ?? throw new KeyNotFoundException("User not found.");

            if (!await userManager.IsInRoleAsync(user, "Professional"))
                throw new UnauthorizedAccessException(
                    "Only registered professionals can create a tenant.");

            var profile = await context.ProfessionalProfiles
                .FirstOrDefaultAsync(x => x.UserId == ownerUserId, ct)
                ?? throw new InvalidOperationException(
                    "Create your professional profile before applying for a business.");

            if (profile.TenantId is not null)
                throw new InvalidOperationException(
                    "You are already associated with a business.");

            var slug = request.Slug.Trim().ToLowerInvariant();

            var slugExists = await context.Tenants
                .AnyAsync(x => x.Slug == slug, ct);

            if (slugExists)
                throw new InvalidOperationException(
                    "This business URL is already in use.");

            var tenant = new Tenant(
                request.Name,
                slug,
                ownerUserId,
                request.Description,
                request.BusinessEmail,
                request.BusinessPhone,
                request.BusinessAddress);

            await context.Tenants.AddAsync(tenant, ct);

            await context.SaveChangesAsync(ct);

            return MapTenant(tenant);
        }

        public async Task<TenantResponse> UpdateTenantAsync(string ownerUserId, Guid tenantId, UpdateTenantRequest request, CancellationToken ct)
        {
            var tenant = await context.Tenants
                .FirstOrDefaultAsync(
                    x => x.Id == tenantId &&
                         x.OwnerUserId == ownerUserId,
                    ct)
                ?? throw new KeyNotFoundException(
                    "Tenant not found or you are not its owner.");

            tenant.UpdateBusinessDetails(
                request.Name,
                request.Description,
                request.BusinessEmail,
                request.BusinessPhone,
                request.BusinessAddress,
                request.LogoUrl);

            await context.SaveChangesAsync(ct);

            return MapTenant(tenant);
        }

        public async Task<TenantResponse?> GetTenantAsync(string ownerUserId, Guid tenantId, CancellationToken ct)
        {
            var tenant = await context.Tenants
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.Id == tenantId &&
                         x.OwnerUserId == ownerUserId,
                    ct);

            return tenant is null ? null : MapTenant(tenant);
        }

        public async Task<TenantResponse> ApproveTenantAsync(Guid tenantId, CancellationToken ct)
        {
            var tenant = await context.Tenants
                .FirstOrDefaultAsync(x => x.Id == tenantId, ct)
                ?? throw new KeyNotFoundException("Tenant not found.");

            var profile = await context.ProfessionalProfiles
                .FirstOrDefaultAsync(
                    x => x.UserId == tenant.OwnerUserId, ct)
                ?? throw new InvalidOperationException(
                    "The tenant owner has no professional profile.");

            tenant.Approve();

            // Only after Admin approval does the founder become associated
            // with the newly approved tenant.
            profile.AssignToTenant(tenant.Id);

            await context.SaveChangesAsync(ct);

            return MapTenant(tenant);
        }

        public async Task<TenantResponse> RejectTenantAsync(Guid tenantId, string reason, CancellationToken ct)
        {
            var tenant = await context.Tenants
                .FirstOrDefaultAsync(x => x.Id == tenantId, ct)
                ?? throw new KeyNotFoundException("Tenant not found.");

            tenant.Reject(reason);

            await context.SaveChangesAsync(ct);

            return MapTenant(tenant);
        }

        private static TenantResponse MapTenant(Tenant tenant)
        {
            return new TenantResponse(
                tenant.Id,
                tenant.Name,
                tenant.Slug,
                tenant.OwnerUserId,
                tenant.Description,
                tenant.BusinessEmail,
                tenant.BusinessPhone,
                tenant.BusinessAddress,
                tenant.LogoUrl,
                tenant.Status);
        }


        public async Task<TenantApplicationResponse> ApplyToTenantAsync(string professionalUserId, ApplyToTenantRequest request, CancellationToken ct)
        {
            var user = await userManager.FindByIdAsync(professionalUserId)
                ?? throw new KeyNotFoundException("Professional account not found.");

            if (!await userManager.IsInRoleAsync(user, "Professional"))
                throw new UnauthorizedAccessException(
                    "Only registered professionals can apply to join a tenant.");

            var profile = await context.ProfessionalProfiles
                .FirstOrDefaultAsync(
                    x => x.UserId == professionalUserId, ct)
                ?? throw new InvalidOperationException(
                    "Create your professional profile before applying.");

            if (profile.TenantId.HasValue)
                throw new InvalidOperationException(
                    "You are already associated with a business.");

            var tenant = await context.Tenants
                .FirstOrDefaultAsync(x => x.Id == request.TenantId, ct)
                ?? throw new KeyNotFoundException("Tenant not found.");

            if (tenant.Status != TenantStatus.Active)
                throw new InvalidOperationException(
                    "You can only apply to an active business.");

            if (tenant.OwnerUserId == professionalUserId)
                throw new InvalidOperationException(
                    "You are already the owner of this business.");

            var existingApplication = await context.TenantProfessionalApplications
                .FirstOrDefaultAsync(
                    x => x.TenantId == request.TenantId &&
                         x.ProfessionalUserId == professionalUserId,
                    ct);

            if (existingApplication is not null)
            {
                if (existingApplication.Status == TenantApplicationStatus.Pending)
                    throw new InvalidOperationException(
                        "You already have a pending application for this business.");

                if (existingApplication.Status == TenantApplicationStatus.Approved)
                    throw new InvalidOperationException(
                        "You have already been approved for this business.");

                existingApplication.Reapply();
            }
            else
            {
                existingApplication = new TenantProfessionalApplication(request.TenantId, professionalUserId);

                await context.TenantProfessionalApplications.AddAsync(
                    existingApplication, ct);
            }

            await context.SaveChangesAsync(ct);

            return new TenantApplicationResponse(
                existingApplication.Id,
                tenant.Id,
                tenant.Name,
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                existingApplication.Status,
                existingApplication.AppliedAtUtc,
                existingApplication.ReviewedAtUtc,
                existingApplication.ReviewReason);
        }

       
        public async Task<IReadOnlyList<TenantApplicationResponse>> GetMyTenantApplicationsAsync(string professionalUserId, CancellationToken ct)
        {
            var applications = await (from application in context.TenantProfessionalApplications.AsNoTracking()
                join tenant in context.Tenants.AsNoTracking()
                    on application.TenantId equals tenant.Id
                where application.ProfessionalUserId == professionalUserId
                orderby application.AppliedAtUtc descending
                select new TenantApplicationResponse(
                    application.Id,
                    tenant.Id,
                    tenant.Name,
                    application.ProfessionalUserId,
                    null,
                    null,
                    null,
                    application.Status,
                    application.AppliedAtUtc,
                    application.ReviewedAtUtc,
                    application.ReviewReason)
            ).ToListAsync(ct);

            return applications;
        }

        public async Task<IReadOnlyList<TenantApplicationResponse>> GetPendingTenantApplicationsAsync(string ownerUserId, CancellationToken ct)
        {
            var tenants = await context.Tenants
                .AsNoTracking()
                .Where(x => x.OwnerUserId == ownerUserId &&
                            x.Status == TenantStatus.Active)
                .Select(x => new
                {
                    x.Id,
                    x.Name
                })
                .ToListAsync(ct);

            if (tenants.Count == 0)
                return [];

            var tenantIds = tenants.Select(x => x.Id).ToList();

            var applications = await (
                from application in context.TenantProfessionalApplications.AsNoTracking()
                join user in context.Users.AsNoTracking()
                    on application.ProfessionalUserId equals user.Id
                join tenant in context.Tenants.AsNoTracking()
                    on application.TenantId equals tenant.Id
                where tenantIds.Contains(application.TenantId) &&
                      application.Status == TenantApplicationStatus.Pending
                orderby application.AppliedAtUtc
                select new TenantApplicationResponse(
                    application.Id,
                    application.TenantId,
                    tenant.Name,
                    user.Id,
                    user.FirstName,
                    user.LastName,
                    user.Email,
                    application.Status,
                    application.AppliedAtUtc,
                    application.ReviewedAtUtc,
                    application.ReviewReason)
            ).ToListAsync(ct);

            return applications;
        }



        public async Task<TenantApplicationResponse> ApproveTenantApplicationAsync(string ownerUserId, Guid applicationId, CancellationToken ct)
        {
            await using var transaction =
                await context.Database.BeginTransactionAsync(ct);

            var application = await context.TenantProfessionalApplications
                .FirstOrDefaultAsync(x => x.Id == applicationId, ct)
                ?? throw new KeyNotFoundException(
                    "Tenant application not found.");

            var tenant = await context.Tenants
                .FirstOrDefaultAsync(x => x.Id == application.TenantId, ct)
                ?? throw new KeyNotFoundException("Tenant not found.");

            if (tenant.OwnerUserId != ownerUserId)
                throw new UnauthorizedAccessException(
                    "You are not authorized to approve applications for this business.");

            if (tenant.Status != TenantStatus.Active)
                throw new InvalidOperationException(
                    "Applications can only be approved for active businesses.");

            var applicant = await userManager.FindByIdAsync(
                application.ProfessionalUserId)
                ?? throw new KeyNotFoundException(
                    "Applicant account not found.");

            var profile = await context.ProfessionalProfiles
                .FirstOrDefaultAsync(
                    x => x.UserId == application.ProfessionalUserId, ct)
                ?? throw new InvalidOperationException(
                    "Applicant does not have a professional profile.");

            if (!await userManager.IsInRoleAsync(applicant, "Professional"))
                throw new InvalidOperationException(
                    "The applicant no longer has the Professional role.");

            if (profile.TenantId.HasValue)
                throw new InvalidOperationException("This professional is already associated with another business.");

            application.Approve();

            profile.AssignToTenant(tenant.Id);
            
            await publishEndpoint.Publish(new TenantApprovedIntegrationEvent(
                    tenant.Id,
                    tenant.OwnerUserId,
                    tenant.Name,
                    tenant.Slug,
                    1L,
                    DateTime.UtcNow),
                ct);

            await publishEndpoint.Publish(new ProfessionalMembershipChangedIntegrationEvent(
                    tenant.Id,
                    application.ProfessionalUserId,
                    "Active",
                    DateTime.UtcNow),
                ct);


            await context.SaveChangesAsync(ct);
            await transaction.CommitAsync(ct);


            return new TenantApplicationResponse(
                application.Id,
                tenant.Id,
                tenant.Name,
                applicant.Id,
                applicant.FirstName,
                applicant.LastName,
                applicant.Email,
                application.Status,
                application.AppliedAtUtc,
                application.ReviewedAtUtc,
                application.ReviewReason);
        }


        public async Task<TenantApplicationResponse> RejectTenantApplicationAsync(string ownerUserId, Guid applicationId, string reason, CancellationToken ct)
        {
            var application = await context.TenantProfessionalApplications
                .FirstOrDefaultAsync(x => x.Id == applicationId, ct)
                ?? throw new KeyNotFoundException(
                    "Tenant application not found.");

            var tenant = await context.Tenants
                .FirstOrDefaultAsync(x => x.Id == application.TenantId, ct)
                ?? throw new KeyNotFoundException("Tenant not found.");

            if (tenant.OwnerUserId != ownerUserId)
                throw new UnauthorizedAccessException(
                    "You are not authorized to reject applications for this business.");

            application.Reject(reason);

            await context.SaveChangesAsync(ct);

            var applicant = await userManager.FindByIdAsync(
                application.ProfessionalUserId);

            return new TenantApplicationResponse(
                application.Id,
                tenant.Id,
                tenant.Name,
                application.ProfessionalUserId,
                applicant?.FirstName,
                applicant?.LastName,
                applicant?.Email,
                application.Status,
                application.AppliedAtUtc,
                application.ReviewedAtUtc,
                application.ReviewReason);
        }

       

        public async Task<CustomerProfilesResponse> UpdateCustomerProfileAsync(string userId, UpdateCustomerProfileRequest request, CancellationToken ct)
        {
            var user = await userManager.Users
                .FirstOrDefaultAsync(x => x.Id == userId, ct);

            if (user is null)
                throw new KeyNotFoundException("Customer account was not found.");

            var profile = await context.CustomerProfiles
                .FirstOrDefaultAsync(x => x.UserId == userId, ct);

            if (profile is null)
                throw new KeyNotFoundException("Customer profile was not found.");

            user.FirstName = request.FirstName?.Trim();
            user.LastName = request.LastName?.Trim();
            user.Address = request.Address?.Trim() ?? string.Empty;
            user.PhoneNumber = request.PhoneNumber?.Trim();
            user.UpdatedAtUtc = DateTime.UtcNow;

            profile.UpdateProfile(request.ProfilePhotoUrl);

            await context.SaveChangesAsync(ct);

            return new CustomerProfilesResponse(
                user.Id,
                user.FirstName,
                user.LastName,
                user.Email,
                user.PhoneNumber,
                user.Address,
                profile.ProfilePhotoUrl);
        }


        public async Task<ProfessionalProfilesResponse> OnboardProfessionalAsync(string userId, OnboardProfessionalRequest request, CancellationToken ct)
        {
            var user = await userManager.FindByIdAsync(userId);

            if (user is null)
                throw new KeyNotFoundException("User account was not found.");

            if (await context.ProfessionalProfiles
                .AnyAsync(x => x.UserId == userId, ct))
            {
                throw new InvalidOperationException(
                    "Professional onboarding has already been started.");
            }

            if (string.IsNullOrWhiteSpace(request.BusinessName) ||
                string.IsNullOrWhiteSpace(request.BusinessSlug))
            {
                throw new ArgumentException(
                    "Business name and business slug are required.");
            }

            var slug = request.BusinessSlug.Trim().ToLowerInvariant();

            if (await context.Tenants.AnyAsync(x => x.Slug == slug, ct))
                throw new InvalidOperationException("This business slug is already in use.");

            if (string.IsNullOrWhiteSpace(request.ProfessionalTitle))
                throw new ArgumentException("Professional title is required.");

            if (string.IsNullOrWhiteSpace(request.TimeZoneId) ||
                !TimeZoneInfo.TryFindSystemTimeZoneById(
                    request.TimeZoneId, out _))
            {
                throw new ArgumentException("A valid time zone is required.");
            }

            await using var transaction =
                await context.Database.BeginTransactionAsync(ct);

            try
            {
                var profile = new ProfessionalProfile(userId, request.ProfessionalTitle.Trim(), request.TimeZoneId);

                profile.UpdateProfile(request.ProfessionalTitle.Trim(), request.Biography, null, request.TimeZoneId);

                var tenant = new Tenant(
                    request.BusinessName.Trim(),
                    slug,
                    userId,
                    request.BusinessDescription,
                    request.BusinessEmail,
                    request.BusinessPhone,
                    request.BusinessAddress);

                await context.ProfessionalProfiles.AddAsync(profile, ct);
                await context.Tenants.AddAsync(tenant, ct);

                if (!await userManager.IsInRoleAsync(user, "Professional"))
                {
                    var roleResult = await userManager.AddToRoleAsync(
                        user, "Professional");

                    if (!roleResult.Succeeded)
                    {
                        throw new InvalidOperationException(
                            string.Join("; ",
                                roleResult.Errors.Select(x => x.Description)));
                    }
                }

                await context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);

                return new ProfessionalProfilesResponse(
                    user.Id,
                    user.FirstName,
                    user.LastName,
                    user.Email,
                    profile.ProfessionalTitle,
                    profile.Biography,
                    profile.ProfilePhotoUrl,
                    profile.TimeZoneId,
                    profile.TenantId,
                    tenant.Name,
                    tenant.Status);
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }


                
        public async Task<ProfessionalProfileResponse> UpdateProfessionalProfileAsync(string userId, UpdateProfessionalProfileRequest request, CancellationToken ct)
        {
            var profile = await context.ProfessionalProfiles
                .FirstOrDefaultAsync(x => x.UserId == userId, ct);

            if (profile is null)
                throw new KeyNotFoundException("Professional profile was not found.");

            if (string.IsNullOrWhiteSpace(request.ProfessionalTitle))
                throw new ArgumentException("Professional title is required.");

            if (string.IsNullOrWhiteSpace(request.TimeZoneId) ||
                !TimeZoneInfo.TryFindSystemTimeZoneById(
                    request.TimeZoneId, out _))
            {
                throw new ArgumentException("A valid time zone is required.");
            }

            profile.UpdateProfile(
                request.ProfessionalTitle.Trim(),
                request.Biography,
                request.ProfilePhotoUrl,
                request.TimeZoneId);

            await context.SaveChangesAsync(ct);


            await publishEndpoint.Publish(new ProfessionalProfileUpdatedIntegrationEvent(
                    userId,
                    request.FirstName ?? string.Empty,
                    request.LastName ?? string.Empty,
                    profile.ProfessionalTitle,
                    profile.Biography,
                    profile.ProfilePhotoUrl,
                    DateTime.UtcNow),
                ct);



            return await GetProfessionalProfileAsync(userId, ct);
        }



        public async Task<PublicProfessionalProfileResponse> GetPublicProfessionalProfileAsync(string professionalUserId, CancellationToken ct)
        {
            var profile = await context.ProfessionalProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    x => x.UserId == professionalUserId, ct);

            if (profile is null)
                throw new KeyNotFoundException("Professional was not found.");

            var tenant = profile.TenantId.HasValue
                ? await context.Tenants
                    .AsNoTracking()
                    .FirstOrDefaultAsync(
                        x => x.Id == profile.TenantId.Value, ct)
                : null;

            if (tenant is null || tenant.Status != TenantStatus.Active)
                throw new KeyNotFoundException("Professional was not found.");

            var user = await userManager.FindByIdAsync(professionalUserId);

            if (user is null)
                throw new KeyNotFoundException("Professional was not found.");

            return new PublicProfessionalProfileResponse(
                         user.Id,
                         user.FirstName,
                         user.LastName,
                         profile.ProfessionalTitle,
                         profile.Biography,
                         profile.ProfilePhotoUrl,
                         tenant.Name,
                         tenant.Description,
                         tenant.LogoUrl);
        }


        public async Task<TenantResponse> UpdateMyBusinessAsync(string ownerUserId, UpdateBusinessRequest request, CancellationToken ct)
        {
            var tenant = await context.Tenants
                .FirstOrDefaultAsync(x => x.OwnerUserId == ownerUserId, ct);

            if (tenant is null)
                throw new KeyNotFoundException("Your business was not found.");

            if (tenant.Status != TenantStatus.Active)
                throw new InvalidOperationException(
                    "Only an approved business can update its business details.");

            tenant.UpdateBusinessDetails(
                request.Name,
                request.Description,
                request.BusinessEmail,
                request.BusinessPhone,
                request.BusinessAddress,
                request.LogoUrl);

            await context.SaveChangesAsync(ct);

            return new TenantResponse(
                tenant.Id,
                tenant.Name,
                tenant.Slug,
                tenant.OwnerUserId,
                tenant.Description,
                tenant.BusinessEmail,
                tenant.BusinessPhone,
                tenant.BusinessAddress,
                tenant.LogoUrl,
                tenant.Status);
        }


        public async Task<ProfessionalStatusResponse> GetProfessionalStatusAsync(string userId, CancellationToken ct)
        {
            var profile = await context.ProfessionalProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.UserId == userId, ct);

            if (profile is null)
                throw new KeyNotFoundException("Professional profile was not found.");

            var tenant = await context.Tenants
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.OwnerUserId == userId, ct);

            return new ProfessionalStatusResponse(
                userId,
                profile.ProfessionalTitle,
                true,
                tenant?.Id ?? profile.TenantId,
                tenant?.Name,
                tenant?.Status,
                tenant?.RejectionReason);
        }


        public async Task<IReadOnlyList<PendingProfessionalResponse>> GetPendingProfessionalsAsync(CancellationToken ct)
        {
            var pending = await (
                from tenant in context.Tenants.AsNoTracking()
                join profile in context.ProfessionalProfiles.AsNoTracking()
                    on tenant.OwnerUserId equals profile.UserId
                join user in context.Users.AsNoTracking()
                    on tenant.OwnerUserId equals user.Id
                where tenant.Status == TenantStatus.PendingApproval
                orderby tenant.CreatedAtUtc
                select new PendingProfessionalResponse(
                    tenant.Id,
                    tenant.Name,
                    tenant.Slug,
                    tenant.OwnerUserId,
                    user.FirstName,
                    user.LastName,
                    user.Email,
                    profile.ProfessionalTitle,
                    tenant.CreatedAtUtc
                )
            ).ToListAsync(ct);

            return pending;
        }


        public async Task<ProfessionalProfilesResponse> ApproveProfessionalAsync(Guid tenantId, CancellationToken ct)
        {
            await using var transaction =
                await context.Database.BeginTransactionAsync(ct);

            try
            {
                var tenant = await context.Tenants
                    .FirstOrDefaultAsync(x => x.Id == tenantId, ct);

                if (tenant is null)
                    throw new KeyNotFoundException("Business application was not found.");

                if (tenant.Status != TenantStatus.PendingApproval)
                    throw new InvalidOperationException(
                        "This business application is no longer pending.");

                var profile = await context.ProfessionalProfiles
                    .FirstOrDefaultAsync(x => x.UserId == tenant.OwnerUserId, ct);

                if (profile is null)
                    throw new InvalidOperationException(
                        "The business owner does not have a professional profile.");

                if (profile.TenantId.HasValue)
                    throw new InvalidOperationException(
                        "This professional is already associated with a business.");

                var user = await userManager.FindByIdAsync(tenant.OwnerUserId);

                if (user is null)
                    throw new InvalidOperationException(
                        "The business owner's account could not be found.");

                tenant.Approve();
                profile.AssignToTenant(tenant.Id);

                await context.SaveChangesAsync(ct);
                await transaction.CommitAsync(ct);

                await publishEndpoint.Publish(
                    new TenantApprovedIntegrationEvent(
                        tenant.Id,
                        tenant.OwnerUserId,
                        tenant.Name,
                        tenant.Slug,
                        1L,
                        DateTime.UtcNow),
                    ct);


                return new ProfessionalProfilesResponse(
                    user.Id,
                    user.FirstName,
                    user.LastName,
                    user.Email,
                    profile.ProfessionalTitle,
                    profile.Biography,
                    profile.ProfilePhotoUrl,
                    profile.TimeZoneId,
                    profile.TenantId,
                    tenant.Name,
                    tenant.Status); 
            }
            catch
            {
                await transaction.RollbackAsync(ct);
                throw;
            }
        }


    }
}
