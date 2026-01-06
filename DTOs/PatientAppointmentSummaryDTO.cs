namespace EHRWebApp.DTOs;


public record PatientAppointmentSummaryDTO(
   string PatientName,

   int TotalAppointment,

    DateTime LastAppointment,

    string LastVisitedDoctor

  
);  