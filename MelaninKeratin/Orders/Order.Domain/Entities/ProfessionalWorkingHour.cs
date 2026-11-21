namespace Order.Domain.Entities
{
    public sealed class ProfessionalWorkingHour
    {
        public Guid Id { get; set; }

        public string ProfessionalId { get; set; } = string.Empty;

        public DayOfWeek DayOfWeek { get; set; }

        public TimeOnly StartTime { get; set; }

        public TimeOnly EndTime { get; set; }

        public bool IsAvailable { get; set; }
    }
}
