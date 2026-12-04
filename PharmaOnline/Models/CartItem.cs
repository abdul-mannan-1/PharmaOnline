using System.ComponentModel.DataAnnotations.Schema;

namespace PharmaOnline.Models;

public class CartItem
{
    public int Id { get; set; }
    public int MedicineId { get; set; }
    public string UserId { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public DateTime AddedAt { get; set; } = DateTime.UtcNow;

    [NotMapped]
    public string? MedicineName { get; set; }
    [NotMapped]
    public decimal? MedicinePrice { get; set; }
    [NotMapped]
    public string? MedicineImageUrl { get; set; }
    [NotMapped]
    public DateTime? MedicineExpiryDate { get; set; }
}
