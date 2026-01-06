// Provides the base classes required for Razor Pages.
// PageModel comes from this namespace.
using Microsoft.AspNetCore.Mvc.RazorPages;

// Enables Entity Framework Core features such as
// AsNoTracking(), LINQ-to-SQL translation, etc.
using Microsoft.EntityFrameworkCore;

// Gives access to the application's DbContext
// (EHRDbContext) which represents the database.
using EHRWebApp.Data;

// Gives access to DTO classes used to send
// formatted/calculated data to the UI.
using EHRWebApp.DTOs;

// All Razor Pages live inside the Pages namespace.
// ASP.NET Core automatically discovers pages here.
namespace EHRWebApp.Pages
{
    // IndexModel is the backend (code-behind)
    // for Pages/Index.cshtml.
    // This class handles requests to the home page (/).
    public class IndexModel : PageModel
    {
        // Holds a reference to the database context.
        // This is used to run LINQ queries against SQL Server.
        private readonly EHRDbContext _context;

        // DbContext is injected automatically by ASP.NET Core
        // using Dependency Injection.
        // This avoids manual object creation and improves testability.
        public IndexModel(EHRDbContext context)
        {
            _context = context;
        }

        // ===================== Data Exposed to UI =====================
        // These properties are read by Index.cshtml.
        // Razor Pages automatically binds these properties
        // so they can be displayed in the UI.

        // Holds the list of pending lab results.
        // Each item is a DTO, not a database entity.
        public List<PendingLabDTO> PendingLabs { get; set; } = new();

        // Holds patient names who do NOT have any
        // pending (incomplete) follow-up.
        public List<string> PatientsWithoutFollowUp { get; set; } = new();

        // Holds doctor productivity data:
        // doctor name + total appointment count.
        public List<DoctorProductivityDTO> DoctorProductivity { get; set; } = new();

        // OnGet() is automatically called when the page
        // is accessed using an HTTP GET request.
        // Example: opening https://localhost:7058/
        public void OnGet()
        {
            // ======================================================
            // 1. Pending Lab Results
            // Business rule:
            // Any lab test with a date earlier than today
            // is considered "pending".
            //
            // Concepts demonstrated:
            // - Join (LabTest + Patient)
            // - Where (filter condition)
            // - OrderBy (sorting)
            // - DTO projection
            // ======================================================
            PendingLabs =
                (from lab in _context.LabTests
                 join patient in _context.Patients
                     on lab.PatientID equals patient.PatientID
                 where lab.TestDate < DateTime.Today
                 orderby lab.TestDate
                 select new PendingLabDTO(
                     // Combine first and last name for display
                     patient.FirstName + " " + patient.LastName,

                     // Lab test type (Blood Sugar, Cholesterol, etc.)
                     lab.TestType,

                     // Date when the test was conducted
                     lab.TestDate
                 ))
                // AsNoTracking tells EF Core that this is
                // a read-only query, improving performance.
                .AsNoTracking()
                // Executes the query and fetches results from SQL Server
                .ToList();

            // ======================================================
            // 2. Patients Without Follow-up
            // Business rule:
            // Select patients who do NOT have any
            // follow-up record with IsCompleted = false.
            //
            // Concepts demonstrated:
            // - Where
            // - Any (translated to NOT EXISTS in SQL)
            // - Projection to simple string values
            // ======================================================
            PatientsWithoutFollowUp =
                _context.Patients
                    .Where(p =>
                        // Check that there is NO follow-up
                        // for this patient that is incomplete
                        !_context.FollowUps.Any(f =>
                            f.PatientID == p.PatientID &&
                            f.IsCompleted == false
                        ))
                    // Project only the patient name for display
                    .Select(p => p.FirstName + " " + p.LastName)
                    .AsNoTracking()
                    .ToList();

            // ======================================================
            // 3. Doctor Productivity Report
            // Business rule:
            // Count how many appointments each doctor has handled.
            //
            // Concepts demonstrated:
            // - GroupBy
            // - Count (aggregation)
            // - Join
            // - OrderByDescending
            // - DTO projection at the final step
            //
            // IMPORTANT:
            // DTO creation is done at the END so the
            // entire query is translated to SQL.
            // ======================================================
            DoctorProductivity =
                _context.Appointments
                    // Group appointments by doctor
                    .GroupBy(a => a.DoctorID)
                    .Select(g => new
                    {
                        // Doctor identifier
                        DoctorID = g.Key,

                        // Total number of appointments
                        AppointmentCount = g.Count()
                    })
                    // Join aggregated data with Doctor table
                    .Join(
                        _context.Doctors,
                        a => a.DoctorID,
                        d => d.DoctorID,
                        (a, d) => new
                        {
                            // Doctor's name for display
                            DoctorName = d.FirstName,

                            // Appointment count from aggregation
                            a.AppointmentCount
                        }
                    )
                    // Sort doctors by highest appointment count
                    .OrderByDescending(x => x.AppointmentCount)
                    // Project final result into a DTO
                    .Select(x => new DoctorProductivityDTO(
                        x.DoctorName,
                        x.AppointmentCount
                    ))
                    .AsNoTracking()
                    .ToList();
        }
    }
}
