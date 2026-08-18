namespace HospitalManagementSystem.DTOs.Payment
{
    public class UpdatePaymentRequest
    {
        public int BillId { get; set; }
        public decimal Amount { get; set; }
        public string? PaymentMethod { get; set; }
    }
}
