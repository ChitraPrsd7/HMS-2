using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Model;

public class Bill
{
    [Key]
    public int BillId { get; set; }

    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    public decimal TotalAmount { get; set; }

    public DateTime BillDate { get; set; } = DateTime.UtcNow;

    [MaxLength(30)]
    public string? PaymentStatus { get; set; } = "Unpaid";

    public ICollection<Payment> Payments { get; set; } = new List<Payment>();
}