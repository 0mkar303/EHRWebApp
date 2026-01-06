using System.ComponentModel.DataAnnotations.Schema;

[Table("Appointment", Schema = "Healthcare")]
public class Appointment
{
    public int AppointmentID { get; set; }
    public int PatientID { get; set; }
    public int DoctorID { get; set; }
    public DateTime AppointmentDate { get; set; }
    public string Status { get; set; } = "";

    // Add this if you want to keep time as a separate property
    public TimeSpan AppointmentTime => AppointmentDate.TimeOfDay; // Extracts the time part from AppointmentDate
}
