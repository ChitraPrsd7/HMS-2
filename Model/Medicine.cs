using System.ComponentModel.DataAnnotations;

namespace HospitalManagementSystem.Model;

public class Medicine
{
    [Key]
    public int MedicineId { get; set; }

    [Required, MaxLength(150)]
    public string MedicineName { get; set; } = string.Empty;

    public int Quantity { get; set; }

    public decimal Price { get; set; }

    [MaxLength(150)]
    public string? Manufacturer { get; set; }
}