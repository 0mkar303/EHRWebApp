using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace YourNamespace.Models
{
    [Table("CriticalLabRule", Schema = "Healthcare")]
    public class CriticalLabRule
    {
        [Key]
        public int CriticalLabRuleID { get; set; }

        [Required]
        [StringLength(50)]
        public string TestType { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal MinCriticalValue { get; set; }

        [Required]
        [Column(TypeName = "decimal(10,2)")]
        public decimal MaxCriticalValue { get; set; }

        [Required]
        [StringLength(255)]
        public string RuleDescription { get; set; }
    }
}
