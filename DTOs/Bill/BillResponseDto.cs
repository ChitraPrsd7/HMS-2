namespace HospitalManagementSystem.DTOs.Bill
{
    public class BillResponseDto
    {
        public int BillId { get; set; }
        public int PatientId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime BillDate { get; set; }
        public string? PaymentStatus { get; set; }
    }
}
