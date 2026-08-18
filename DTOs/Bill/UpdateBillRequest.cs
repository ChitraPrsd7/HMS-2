namespace HospitalManagementSystem.DTOs.Bill
{
    public class UpdateBillRequest
    {
        public int PatientId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime? BillDate { get; set; }
        public string? PaymentStatus { get; set; }
    }
}
