namespace HospitalManagementSystem.DTOs.Dashboard
{
    public class AdminDashboardDto
    {
        public int TotalPatients { get; set; }
        public int TotalDoctors { get; set; }
        public int TotalNurses { get; set; }
        public int TotalDepartments { get; set; }
        public int TotalRooms { get; set; }
        public int TotalMedicines { get; set; }
        public int AppointmentsToday { get; set; }
        public int TotalAppointments { get; set; }
        public int PendingBillsCount { get; set; }
        public decimal TotalRevenue { get; set; }
    }

    public class DoctorDashboardDto
    {
        public int DoctorId { get; set; }
        public string DoctorName { get; set; } = string.Empty;
        public string? DepartmentName { get; set; }
        public int AppointmentsTodayCount { get; set; }
        public int TotalAppointmentsCount { get; set; }
        public int UniquePatientsTreatedCount { get; set; }
    }

    public class PatientDashboardDto
    {
        public int PatientId { get; set; }
        public string PatientName { get; set; } = string.Empty;
        public int UpcomingAppointmentsCount { get; set; }
        public int TotalAppointmentsCount { get; set; }
        public int ReportsCount { get; set; }
        public decimal OutstandingBillsAmount { get; set; }
        public int TotalBillsCount { get; set; }
    }
}
