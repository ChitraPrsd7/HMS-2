namespace HospitalManagementSystem.DTOs.Medicine
{
    public class CreateMedicineRequest
    {
        public string MedicineName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string? Manufacturer { get; set; }
    }
}
