using System.ComponentModel.DataAnnotations.Schema;

[Table("FollowUp", Schema = "Healthcare")]
public class FollowUp
{
    public int FollowUpID { get; set; }
    public int PatientID { get; set; }
    public int DoctorID { get; set; }
    public DateTime DueDate { get; set; }
    public bool IsCompleted { get; set; }
}
