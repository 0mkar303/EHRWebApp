namespace EHRWebApp.DTOs
{
    public record AppointmentConflictDTO
    {
        public string DoctorName { get; init; }
        public DateTime AppointmentDate { get; init; }
        public TimeSpan AppointmentTime { get; init; }
        public string AvailabilityStatus { get; init; }
    }
}
