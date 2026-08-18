namespace HospitalManagementSystem.DTOs.Report
{
    public class UpdateReportRequest
    {
        public int? PatientId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime? ReportDate { get; set; }
    }
}
