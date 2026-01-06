using System.ComponentModel.DataAnnotations.Schema;

namespace EHRWebApp.Models;

// Explicit mapping avoids EF Core guessing table names
[Table("Patient", Schema = "Healthcare")]
public class Patient
{
    public int PatientID { get; set; }
    public string FirstName { get; set; } = "";
    public string LastName { get; set; } = "";
    public bool IsActive { get; set; }
}
