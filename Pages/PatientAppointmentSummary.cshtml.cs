using System.Linq;
using EHRWebApp.Data;
using EHRWebApp.DTOs;
using EHRWebApp.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;

namespace EHRWebApp.Pages
{
    public class PatientAppointmentSummaryModel : PageModel
    {
        private readonly EHRDbContext _context;

        public PatientAppointmentSummaryModel(EHRDbContext context)
        {
            _context = context;
        }

        // List to hold the patient appointment summaries
        public List<PatientAppointmentSummaryDTO> AppointmentSummaries { get; set; }

        public void OnGet()
        {
            var today = DateTime.Today;  // Get today's date (without time component)

            // Query for past appointments before today
            var groupedAppointments = _context.Appointments
                .Where(a => a.Status != "" && a.AppointmentDate.Date < today)  // .Date ensures only date part is compared
                .AsNoTracking()
                .GroupBy(a => a.PatientID) // Group by patient ID
                .ToList(); // Materialize the grouped data

            // Get all patients and doctors to reduce redundant DB queries
            var patients = _context.Patients.ToDictionary(p => p.PatientID, p => p.FirstName + " " + p.LastName);
            var doctors = _context.Doctors.ToDictionary(d => d.DoctorID, d => d.FirstName);

            // Project the grouped data into PatientAppointmentSummaryDTO
            AppointmentSummaries = groupedAppointments
                .Select(g =>
                {
                    var lastAppointment = g.OrderByDescending(a => a.AppointmentDate).FirstOrDefault(); // Get the most recent appointment
                    var patientName = patients.ContainsKey(g.Key) ? patients[g.Key] : "Unknown"; // Get the patient's full name from the pre-fetched dictionary
                    var lastVisitedDoctor = lastAppointment != null && doctors.ContainsKey(lastAppointment.DoctorID)
                        ? doctors[lastAppointment.DoctorID]
                        : null; // Get the doctor's name if available

                    // Return the DTO
                    return new PatientAppointmentSummaryDTO(
                        patientName,
                        g.Count(), // Total number of appointments
                        lastAppointment?.AppointmentDate ?? default, // Most recent appointment date
                        lastVisitedDoctor // Last visited doctor
                    );
                })
                .Where(dto => dto.TotalAppointment > 0) // Only include patients with at least one appointment
                .DistinctBy(dto => dto.PatientName) // Ensure uniqueness by PatientName (or PatientID)
                .OrderByDescending(dto => dto.LastAppointment) // Sort by the most recent appointment date
                .ToList();
        }
    }
}
