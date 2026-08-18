namespace HospitalManagementSystem.DTOs.Report
{
    public class ReportResponseDto
    {
        public int ReportId { get; set; }
        public int PatientId { get; set; }
        public string? PatientName { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public DateTime ReportDate { get; set; }
    }
}
