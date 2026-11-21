using Identity.Api.Models.Enums;

namespace Identity.Api.Models.Entities
{
    public class TenantProfessionalApplication
    {
        public Guid Id { get; private set; }

        public Guid TenantId { get; private set; }

        public string ProfessionalUserId { get; private set; } = string.Empty;

        public TenantApplicationStatus Status { get; private set; }

        public DateTime AppliedAtUtc { get; private set; }

        public DateTime? ReviewedAtUtc { get; private set; }

        public string? ReviewReason { get; private set; }

        private TenantProfessionalApplication() { }

        public TenantProfessionalApplication(
            Guid tenantId,
            string professionalUserId)
        {
            if (tenantId == Guid.Empty)
                throw new ArgumentException("Tenant ID is required.");

            if (string.IsNullOrWhiteSpace(professionalUserId))
                throw new ArgumentException("Professional user ID is required.");

            Id = Guid.NewGuid();
            TenantId = tenantId;
            ProfessionalUserId = professionalUserId;
            Status = TenantApplicationStatus.Pending;
            AppliedAtUtc = DateTime.UtcNow;
        }

        public void Reapply()
        {
            if (Status != TenantApplicationStatus.Rejected)
                throw new InvalidOperationException(
                    "Only rejected applications can be resubmitted.");

            Status = TenantApplicationStatus.Pending;
            AppliedAtUtc = DateTime.UtcNow;
            ReviewedAtUtc = null;
            ReviewReason = null;
        }

        public void Approve()
        {
            if (Status != TenantApplicationStatus.Pending)
                throw new InvalidOperationException(
                    "Only pending applications can be approved.");

            Status = TenantApplicationStatus.Approved;
            ReviewedAtUtc = DateTime.UtcNow;
            ReviewReason = null;
        }

        public void Reject(string reason)
        {
            if (Status != TenantApplicationStatus.Pending)
                throw new InvalidOperationException(
                    "Only pending applications can be rejected.");

            if (string.IsNullOrWhiteSpace(reason))
                throw new ArgumentException("A rejection reason is required.");

            Status = TenantApplicationStatus.Rejected;
            ReviewedAtUtc = DateTime.UtcNow;
            ReviewReason = reason.Trim();
        }
    }
}
