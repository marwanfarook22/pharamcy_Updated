namespace PharmacyInventory.API.Models;

public class Payment
{
    public int Id { get; set; }
    public int OrderId { get; set; }
    public DateTime PaymentDate { get; set; } = DateTime.UtcNow;
    public decimal Amount { get; set; }
    public string Method { get; set; } = "Cash"; // Cash, Credit Card, Wallet
    public string? InstapayPhoneNumber { get; set; }
    public string? InstapayReceiptFileName { get; set; }
    public string? InstapayReceiptMimeType { get; set; }
    public byte[]? InstapayReceiptData { get; set; }
    public decimal? InstapayAmount { get; set; }
    public DateTime? InstapayTransactionDate { get; set; }

    // Navigation properties
    public Order Order { get; set; } = null!;
}

