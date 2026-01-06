using System.ComponentModel.DataAnnotations.Schema;

[Table("Doctor", Schema = "Healthcare")]
public class Doctor
{
    public int DoctorID { get; set; }
    public string FirstName { get; set; } = "";
    public string Specialty { get; set; } = "";
}
