using EHRWebApp.Data;
using EHRWebApp.DTOs;
using EHRWebApp.Models;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;

namespace YourNamespace.Pages
{
    public class CriticalLabResultsModel : PageModel
    {
        private readonly EHRDbContext _context;

        public CriticalLabResultsModel(EHRDbContext context)
        {
            _context = context;
        }

        public List<CriticalLabAlertDTO> CriticalLabAlerts { get; set; }

        public void OnGet()
        {
            // Fetch lab test results and join them with critical lab rules
            var query = from labTest in _context.LabTests
                        join rule in _context.CriticalLabRules
                        on labTest.TestType equals rule.TestType
                        where labTest.Result < rule.MinCriticalValue || labTest.Result > rule.MaxCriticalValue
                        select new
                        {
                            labTest.PatientID,
                            labTest.TestType,
                            labTest.Result,
                            rule.RuleDescription,
                            rule.MinCriticalValue,
                            rule.MaxCriticalValue
                        };

            // Fetch all results from the database and eliminate duplicates
            var results = query.ToList()
                               .GroupBy(r => new { r.PatientID, r.TestType, r.Result })  // Group by PatientID, TestType, and Result
                               .Select(g => g.First())  // Take the first entry from each group (eliminate duplicates)
                               .ToList();

            // Map the results to CriticalLabAlertDTO and calculate priorities
            CriticalLabAlerts = results
                .Select(r => new CriticalLabAlertDTO
                {
                    PatientName = _context.Patients
                        .Where(p => p.PatientID == r.PatientID)
                        .Select(p => p.FirstName + " " + p.LastName)
                        .FirstOrDefault(),
                    TestType = r.TestType,
                    ResultValue = r.Result,
                    RuleDescription = r.RuleDescription,
                    Priority = GetPriority(r.TestType, r.Result)
                }).ToList();

            // Sort by priority first, then by result value to handle ties (most critical first)
            CriticalLabAlerts = CriticalLabAlerts
                .OrderBy(r => r.Priority)  // Lower priority numbers are more critical
                .ThenByDescending(r => r.ResultValue)  // Sort by result value for tie-breaking
                .ToList();
        }

        // Priority logic based on test type and result
        private int GetPriority(string testType, decimal result)
        {
            switch (testType)
            {
                case "Blood Sugar":
                    if (result < 50 || result > 300) return 1;  // Immediate Life-Threatening
                    break;
                case "Potassium":
                    if (result < 2.5m || result > 6.0m) return 1; // Immediate Life-Threatening
                    break;
                case "Oxygen Saturation":
                    if (result < 85) return 1;  // Immediate Life-Threatening
                    break;
                case "Hemoglobin":
                    if (result < 7) return 2;  // Severe Critical
                    break;
                case "Creatinine":
                    if (result > 4.0m) return 3;  // Moderate Risk
                    break;
            }
            return 4;  // Normal / Non-Critical
        }
    }
}
