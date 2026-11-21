using Order.Domain.Enums;

namespace Order.Domain.Entities
{
    public sealed class Booking
    {
        public Guid Id { get; private set; }

        public string CustomerId { get; private set; } = string.Empty;

        public string ProfessionalId { get; private set; } = string.Empty;

        public Guid TenantId { get; private set; }

        public Guid ServiceId { get; private set; }

        public string ServiceName { get; private set; } = string.Empty;

        public decimal ServicePrice { get; private set; }

        public int DurationMinutes { get; private set; }

        public DateTime StartTimeUtc { get; private set; }

        public DateTime EndTimeUtc { get; private set; }

        public BookingStatus Status { get; private set; }

        public string? PaymentReference { get; private set; }

        public DateTime? ReservationExpiresAtUtc { get; private set; }

        public DateTime CreatedAtUtc { get; private set; }

        public DateTime? ConfirmedAtUtc { get; private set; }

        private Booking() { }

        public Booking(string customerId, string professionalId, Guid tenantId, Guid serviceId, string serviceName,
            decimal servicePrice, int durationMinutes, DateTime startTimeUtc, DateTime nowUtc, string paymentReference)
        {
            if (string.IsNullOrWhiteSpace(customerId))
                throw new ArgumentException("Customer ID is required.");

            if (string.IsNullOrWhiteSpace(professionalId))
                throw new ArgumentException("Professional ID is required.");

            if (tenantId == Guid.Empty)
                throw new ArgumentException("Tenant ID is required.");

            if (serviceId == Guid.Empty)
                throw new ArgumentException("Service ID is required.");

            if (string.IsNullOrWhiteSpace(serviceName))
                throw new ArgumentException("Service name is required.");

            if (servicePrice <= 0)
                throw new ArgumentException("Service price must be positive.");

            if (durationMinutes <= 0)
                throw new ArgumentException("Service duration must be positive.");

            if (startTimeUtc <= nowUtc)
                throw new InvalidOperationException(
                    "Appointment must be scheduled in the future.");

            if (string.IsNullOrWhiteSpace(paymentReference))
                throw new ArgumentException("Payment reference is required.");

            Id = Guid.NewGuid();

            CustomerId = customerId;
            ProfessionalId = professionalId;
            TenantId = tenantId;
            ServiceId = serviceId;

            ServiceName = serviceName;
            ServicePrice = servicePrice;
            DurationMinutes = durationMinutes;

            StartTimeUtc = DateTime.SpecifyKind(
                startTimeUtc, DateTimeKind.Utc);

            EndTimeUtc = StartTimeUtc.AddMinutes(durationMinutes);

            Status = BookingStatus.PendingPayment;

            PaymentReference = paymentReference;

            CreatedAtUtc = nowUtc;

            ReservationExpiresAtUtc = nowUtc.AddMinutes(15);
        }

        public void ConfirmPayment(
            string paymentReference,
            DateTime nowUtc)
        {
            if (Status != BookingStatus.PendingPayment)
                throw new InvalidOperationException(
                    "Only pending bookings can be confirmed.");

            if (ReservationExpiresAtUtc <= nowUtc)
                throw new InvalidOperationException(
                    "The booking reservation has expired.");

            if (PaymentReference != paymentReference)
                throw new InvalidOperationException(
                    "Payment reference does not match this booking.");

            Status = BookingStatus.Confirmed;

            ConfirmedAtUtc = nowUtc;

            ReservationExpiresAtUtc = null;
        }

        public void Cancel(string customerId)
        {
            if (CustomerId != customerId)
                throw new UnauthorizedAccessException(
                    "You cannot cancel another customer's booking.");

            if (Status != BookingStatus.PendingPayment &&
                Status != BookingStatus.Confirmed)
            {
                throw new InvalidOperationException(
                    "This booking cannot be cancelled.");
            }

            Status = BookingStatus.Cancelled;

            ReservationExpiresAtUtc = null;
        }

        public void Expire(DateTime nowUtc)
        {
            if (Status != BookingStatus.PendingPayment)
                throw new InvalidOperationException(
                    "Only pending bookings can expire.");

            if (ReservationExpiresAtUtc > nowUtc)
                throw new InvalidOperationException(
                    "The reservation has not expired.");

            Status = BookingStatus.Expired;

            ReservationExpiresAtUtc = null;
        }
    }
}
