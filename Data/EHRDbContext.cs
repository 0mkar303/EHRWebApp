using EHRWebApp.DTOs;
using EHRWebApp.Models;
using Microsoft.AspNetCore.SignalR.Protocol;
using Microsoft.EntityFrameworkCore;
using System.Numerics;
using YourNamespace.Models;

// DbContext represents a session with the database.
// It acts as the main entry point through which EF Core
// communicates with SQL Server and executes LINQ queries.
namespace EHRWebApp.Data
{
    public class EHRDbContext : DbContext
    {
        // The constructor receives configuration options
        // (such as connection string and provider) and passes
        // them to the base DbContext class.
        public EHRDbContext(DbContextOptions<EHRDbContext> options)
            : base(options) { }

        // ===================== DbSet Definitions =====================
        // Each DbSet<T> represents ONE table in the database.
        // EF Core uses these properties to:
        // 1. Generate SQL queries from LINQ
        // 2. Track changes (Add / Update / Delete)
        // 3. Map C# objects to database rows

        // Represents the Healthcare.Patient table.
        // Allows querying patients using LINQ:
        // _context.Patients.Where(p => p.IsActive)
        public DbSet<Patient> Patients => Set<Patient>();

        // Represents the Healthcare.Doctor table.
        // Used to fetch doctor details, join with appointments,
        // and generate productivity reports.
        public DbSet<Doctor> Doctors => Set<Doctor>();

        // Represents the Healthcare.Appointment table.
        // Used for grouping, counting, and joining appointments
        // to calculate doctor productivity.
        public DbSet<Appointment> Appointments => Set<Appointment>();

        // Represents the Healthcare.LabTest table.
        // Used to fetch lab tests and apply business rules
        // such as identifying pending lab results.
        public DbSet<LabTest> LabTests => Set<LabTest>();

        // Represents the Healthcare.FollowUp table.
        // Used to determine whether a patient has any
        // pending (not completed) follow-ups.
        public DbSet<FollowUp> FollowUps => Set<FollowUp>();

        


        // DbSet for CriticalLabRule
        public DbSet<CriticalLabRule> CriticalLabRules { get; set; }

        // This could be for holding the LabTest table if you want to reference the test results
        public DbSet<LabTest> LabResults { get; set; }

        public DbSet<DoctorAvailability> DoctorAvailabilities { get; set; }

    }
}
