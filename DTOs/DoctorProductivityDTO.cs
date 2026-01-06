namespace EHRWebApp.DTOs;

// This DTO represents a summarized view of doctor activity.
// It is NOT a database table and is NOT tracked by EF Core.
// It is used only to send calculated data to the UI.
public record DoctorProductivityDTO(

    // Stores the doctor's name.
    // This value comes from the Doctor table,
    // but is selected explicitly in the LINQ query.
    string DoctorName,

    // Holds the total number of appointments handled by the doctor.
    // This value is calculated using GroupBy and Count in LINQ.
    int AppointmentCount
);
