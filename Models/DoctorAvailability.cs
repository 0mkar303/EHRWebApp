using System.ComponentModel.DataAnnotations.Schema;

namespace EHRWebApp.Models
{
    [Table("DoctorAvailability", Schema = "Healthcare")]
    public record DoctorAvailability
    {
        public int DoctorAvailabilityID { get; init; }  // Primary key
        public int DoctorID { get; init; }
        public DateTime AvailableDate { get; init; }
        public TimeSpan StartTime { get; init; }
        public TimeSpan EndTime { get; init; }
        public string AvailabilityStatus { get; init; } = "Available"; // Default is Available
    }
}
