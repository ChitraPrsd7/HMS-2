namespace HospitalManagementSystem.Model
{
    public class Department
    {
        public int DepartmentId { get; set; }

        public string? DepartmentName { get; set; }

        public string? Description { get; set; }

        // Navigation collections
        public ICollection<Doctor> Doctors { get; set; }
            = new List<Doctor>();

        public ICollection<Nurse> Nurses { get; set; }
            = new List<Nurse>();

        public ICollection<Room> Rooms { get; set; }
            = new List<Room>();

        public ICollection<Appointment> Appointments { get; set; }
            = new List<Appointment>();
    }
}