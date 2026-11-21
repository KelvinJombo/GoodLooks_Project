using Identity.Api.Models.Enums;

namespace Identity.Api.Models.Entities
{
    public class Tenant
    {
        public Guid Id { get; private set; }

        public string Name { get; private set; } = string.Empty;

        public string Slug { get; private set; } = string.Empty;

        // The professional who originally created the business.
        public string OwnerUserId { get; private set; } = string.Empty;

        public string? Description { get; private set; }

        public string? BusinessEmail { get; private set; }

        public string? BusinessPhone { get; private set; }

        public string? BusinessAddress { get; private set; }

        public string? LogoUrl { get; private set; }

        public TenantStatus Status { get; private set; }

        public string? RejectionReason { get; private set; }

        public DateTime CreatedAtUtc { get; private set; }

        public DateTime UpdatedAtUtc { get; private set; }

        private Tenant() { }

        public Tenant(
            string name,
            string slug,
            string ownerUserId,
            string? description,
            string? businessEmail,
            string? businessPhone,
            string? businessAddress)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Business name is required.");

            if (string.IsNullOrWhiteSpace(slug))
                throw new ArgumentException("Business slug is required.");

            if (string.IsNullOrWhiteSpace(ownerUserId))
                throw new ArgumentException("Business owner is required.");

            Id = Guid.NewGuid();
            Name = name.Trim();
            Slug = slug.Trim().ToLowerInvariant();
            OwnerUserId = ownerUserId;
            Description = description;
            BusinessEmail = businessEmail;
            BusinessPhone = businessPhone;
            BusinessAddress = businessAddress;

            Status = TenantStatus.PendingApproval;

            CreatedAtUtc = DateTime.UtcNow;
            UpdatedAtUtc = CreatedAtUtc;
        }

        public void UpdateBusinessDetails(
            string name,
            string? description,
            string? businessEmail,
            string? businessPhone,
            string? businessAddress,
            string? logoUrl)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Business name is required.");

            Name = name.Trim();
            Description = description;
            BusinessEmail = businessEmail;
            BusinessPhone = businessPhone;
            BusinessAddress = businessAddress;
            LogoUrl = logoUrl;

            UpdatedAtUtc = DateTime.UtcNow;
        }

        public void Approve()
        {
            if (Status != TenantStatus.PendingApproval)
                throw new InvalidOperationException(
                    "Only pending tenant applications can be approved.");

            Status = TenantStatus.Active;
            UpdatedAtUtc = DateTime.UtcNow;
        }

        public void Reject(string reason)
        {
            if (Status != TenantStatus.PendingApproval)
                throw new InvalidOperationException(
                    "Only pending tenant applications can be rejected.");

            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("A rejection reason is required.");

            Status = TenantStatus.Rejected;
            RejectionReason = reason;
            UpdatedAtUtc = DateTime.UtcNow;
        }

        public void Suspend()
        {
            if (Status != TenantStatus.Active)
                throw new InvalidOperationException(
                    "Only active tenants can be suspended.");

            Status = TenantStatus.Suspended;
            UpdatedAtUtc = DateTime.UtcNow;
        }
    }
}
