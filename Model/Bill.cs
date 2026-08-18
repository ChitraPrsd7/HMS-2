using HospitalManagementSystem.Model;

public class Bill
{
    public int BillId { get; set; }

    public int PatientId { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime BillDate { get; set; }

    public string? PaymentStatus { get; set; }

    public Patient? Patient { get; set; }

    public ICollection<Payment>? Payments { get; set; }
}