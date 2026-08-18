using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Model
{
    public class Report
    {
        [Key]
        public int ReportId { get; set; }

        public int PatientId { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public DateTime ReportDate { get; set; }

        public Patient? Patient { get; set; }
    }
}