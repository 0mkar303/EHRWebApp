namespace EHRWebApp.DTOs
{
    public class CriticalLabAlertDTO
    {
        public string PatientName { get; set; }
        public string TestType { get; set; }
        public decimal ResultValue { get; set; }
        public string RuleDescription { get; set; }
        public int Priority { get; set; }
    }
}
