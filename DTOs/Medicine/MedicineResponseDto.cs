namespace HospitalManagementSystem.DTOs.Medicine
{
    public class MedicineResponseDto
    {
        public int MedicineId { get; set; }
        public string MedicineName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public string? Manufacturer { get; set; }
    }
}
