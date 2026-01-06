using System.ComponentModel.DataAnnotations.Schema;

[Table("LabTest", Schema = "Healthcare")]
public class LabTest
{
    public int LabTestID { get; set; }
    public int PatientID { get; set; }
    public string TestType { get; set; } = "";
    public decimal Result { get; set; }
    public DateTime TestDate { get; set; }
}
