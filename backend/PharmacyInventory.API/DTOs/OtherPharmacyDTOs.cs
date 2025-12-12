namespace PharmacyInventory.API.DTOs;

public class OtherPharmacyDto
{
    public int Id { get; set; }
    public string PharmacyName { get; set; } = string.Empty;
    public int MedicineId { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public int BatchId { get; set; }
    public string BatchNumber { get; set; } = string.Empty;
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal TotalAmount { get; set; }
    public DateTime SaleDate { get; set; }
    public string Status { get; set; } = string.Empty;
    public string? Notes { get; set; }
}

public class CreateOtherPharmacyDto
{
    public string PharmacyName { get; set; } = string.Empty;
    public int MedicineId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }
    public string Status { get; set; } = "Completed";
    public string? Notes { get; set; }
}

public class UpdateOtherPharmacyDto
{
    public string? PharmacyName { get; set; }
    public int? MedicineId { get; set; }
    public int? Quantity { get; set; }
    public decimal? UnitPrice { get; set; }
    public string? Status { get; set; }
    public string? Notes { get; set; }
}









