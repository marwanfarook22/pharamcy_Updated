namespace PharmacyInventory.API.Models;

public class OtherPharmacy
{
    public int Id { get; set; }
    public string PharmacyName { get; set; } = string.Empty;
    public int? PharmacyId { get; set; } // Optional reference to Pharmacy master table
    public int MedicineId { get; set; }
    public int BatchId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime SaleDate { get; set; } = DateTime.UtcNow;
    public string Status { get; set; } = "Completed";
    public string? Notes { get; set; }

    // Navigation properties
    public Medicine Medicine { get; set; } = null!;
    public MedicineBatch Batch { get; set; } = null!;
    public Pharmacy? Pharmacy { get; set; }
}

