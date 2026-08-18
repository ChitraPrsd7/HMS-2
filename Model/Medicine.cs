namespace HospitalManagementSystem.Model
{
    public class Medicine
    {
        public int MedicineId { get; set; }

        public string? MedicineName { get; set; }

        public int Quantity { get; set; }

        public decimal Price { get; set; }

        public string? Manufacturer { get; set; }
    }
}