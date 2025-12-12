using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PharmacyInventory.API.Data;
using PharmacyInventory.API.DTOs;
using PharmacyInventory.API.Models;

namespace PharmacyInventory.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Pharmacist")]
public class OtherPharmaciesController : ControllerBase
{
    private readonly AppDbContext _context;

    public OtherPharmaciesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<OtherPharmacyDto>>> GetOtherPharmacies([FromQuery] string? pharmacyName, [FromQuery] int? medicineId)
    {
        var query = _context.OtherPharmacies
            .Include(op => op.Medicine)
            .Include(op => op.Batch)
            .AsQueryable();

        if (!string.IsNullOrEmpty(pharmacyName))
        {
            query = query.Where(op => op.PharmacyName.Contains(pharmacyName));
        }

        if (medicineId.HasValue)
        {
            query = query.Where(op => op.MedicineId == medicineId.Value);
        }

        var otherPharmacies = await query.OrderByDescending(op => op.SaleDate).ToListAsync();

        var result = otherPharmacies.Select(op => new OtherPharmacyDto
        {
            Id = op.Id,
            PharmacyName = op.PharmacyName,
            MedicineId = op.MedicineId,
            MedicineName = op.Medicine?.Name ?? "Unknown",
            BatchId = op.BatchId,
            BatchNumber = op.Batch?.BatchNumber ?? "N/A",
            Quantity = op.Quantity,
            UnitPrice = op.UnitPrice,
            TotalAmount = op.TotalAmount,
            SaleDate = op.SaleDate,
            Status = op.Status,
            Notes = op.Notes
        }).ToList();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OtherPharmacyDto>> GetOtherPharmacy(int id)
    {
        var otherPharmacy = await _context.OtherPharmacies
            .Include(op => op.Medicine)
            .Include(op => op.Batch)
            .FirstOrDefaultAsync(op => op.Id == id);

        if (otherPharmacy == null)
        {
            return NotFound();
        }

        var result = new OtherPharmacyDto
        {
            Id = otherPharmacy.Id,
            PharmacyName = otherPharmacy.PharmacyName,
            MedicineId = otherPharmacy.MedicineId,
            MedicineName = otherPharmacy.Medicine?.Name ?? "Unknown",
            BatchId = otherPharmacy.BatchId,
            BatchNumber = otherPharmacy.Batch?.BatchNumber ?? "N/A",
            Quantity = otherPharmacy.Quantity,
            UnitPrice = otherPharmacy.UnitPrice,
            TotalAmount = otherPharmacy.TotalAmount,
            SaleDate = otherPharmacy.SaleDate,
            Status = otherPharmacy.Status,
            Notes = otherPharmacy.Notes
        };

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<OtherPharmacyDto>> CreateOtherPharmacy([FromBody] CreateOtherPharmacyDto createDto)
    {
        // Validate medicine exists
        var medicine = await _context.Medicines.FindAsync(createDto.MedicineId);
        if (medicine == null)
        {
            return BadRequest(new { message = "Medicine not found" });
        }

        // Check available stock
        var totalStock = await _context.MedicineBatches
            .Where(b => b.MedicineId == createDto.MedicineId && b.Quantity > 0)
            .SumAsync(b => b.Quantity);

        if (totalStock < createDto.Quantity)
        {
            return BadRequest(new { message = $"Insufficient stock. Available: {totalStock}, Requested: {createDto.Quantity}" });
        }

        // Get batches sorted by expiry date (FEFO)
        var batches = await _context.MedicineBatches
            .Where(b => b.MedicineId == createDto.MedicineId && b.Quantity > 0)
            .OrderBy(b => b.ExpiryDate)
            .ToListAsync();

        var remainingQuantity = createDto.Quantity;
        var batchId = 0;
        var batchNumber = "";

        // Use FEFO to allocate from batches
        foreach (var batch in batches)
        {
            if (remainingQuantity <= 0) break;

            var quantityToTake = Math.Min(remainingQuantity, batch.Quantity);

            // Use the first batch for the record
            if (batchId == 0)
            {
                batchId = batch.Id;
                batchNumber = batch.BatchNumber;
            }

            // Update batch quantity
            batch.Quantity -= quantityToTake;
            remainingQuantity -= quantityToTake;
        }

        // Calculate total amount
        var totalAmount = createDto.UnitPrice * createDto.Quantity;

        // Create the record
        var otherPharmacy = new OtherPharmacy
        {
            PharmacyName = createDto.PharmacyName,
            MedicineId = createDto.MedicineId,
            BatchId = batchId,
            Quantity = createDto.Quantity,
            UnitPrice = createDto.UnitPrice,
            TotalAmount = totalAmount,
            SaleDate = DateTime.UtcNow,
            Status = createDto.Status,
            Notes = createDto.Notes
        };

        _context.OtherPharmacies.Add(otherPharmacy);
        await _context.SaveChangesAsync();

        // Reload with navigation properties
        var created = await _context.OtherPharmacies
            .Include(op => op.Medicine)
            .Include(op => op.Batch)
            .FirstOrDefaultAsync(op => op.Id == otherPharmacy.Id);

        var result = new OtherPharmacyDto
        {
            Id = created!.Id,
            PharmacyName = created.PharmacyName,
            MedicineId = created.MedicineId,
            MedicineName = created.Medicine?.Name ?? "Unknown",
            BatchId = created.BatchId,
            BatchNumber = created.Batch?.BatchNumber ?? "N/A",
            Quantity = created.Quantity,
            UnitPrice = created.UnitPrice,
            TotalAmount = created.TotalAmount,
            SaleDate = created.SaleDate,
            Status = created.Status,
            Notes = created.Notes
        };

        return CreatedAtAction(nameof(GetOtherPharmacy), new { id = otherPharmacy.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateOtherPharmacy(int id, [FromBody] UpdateOtherPharmacyDto updateDto)
    {
        var otherPharmacy = await _context.OtherPharmacies.FindAsync(id);

        if (otherPharmacy == null)
        {
            return NotFound();
        }

        // If updating quantity or medicine, we need to handle stock adjustments
        if (updateDto.Quantity.HasValue || updateDto.MedicineId.HasValue)
        {
            return BadRequest(new { message = "Cannot update quantity or medicine. Please create a new record or delete and recreate." });
        }

        if (updateDto.PharmacyName != null) otherPharmacy.PharmacyName = updateDto.PharmacyName;
        if (updateDto.UnitPrice.HasValue)
        {
            otherPharmacy.UnitPrice = updateDto.UnitPrice.Value;
            otherPharmacy.TotalAmount = otherPharmacy.UnitPrice * otherPharmacy.Quantity;
        }
        if (updateDto.Status != null) otherPharmacy.Status = updateDto.Status;
        if (updateDto.Notes != null) otherPharmacy.Notes = updateDto.Notes;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteOtherPharmacy(int id)
    {
        var otherPharmacy = await _context.OtherPharmacies.FindAsync(id);

        if (otherPharmacy == null)
        {
            return NotFound();
        }

        // Restore stock to batch
        var batch = await _context.MedicineBatches.FindAsync(otherPharmacy.BatchId);
        if (batch != null)
        {
            batch.Quantity += otherPharmacy.Quantity;
        }

        _context.OtherPharmacies.Remove(otherPharmacy);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpGet("stats/revenue")]
    public async Task<ActionResult<object>> GetRevenueStats()
    {
        var totalRevenue = await _context.OtherPharmacies
            .Where(op => op.Status == "Completed")
            .SumAsync(op => op.TotalAmount);

        var totalSales = await _context.OtherPharmacies
            .Where(op => op.Status == "Completed")
            .CountAsync();

        var salesByPharmacy = await _context.OtherPharmacies
            .Where(op => op.Status == "Completed")
            .GroupBy(op => op.PharmacyName)
            .Select(g => new
            {
                PharmacyName = g.Key,
                TotalRevenue = g.Sum(op => op.TotalAmount),
                TotalSales = g.Count()
            })
            .OrderByDescending(x => x.TotalRevenue)
            .ToListAsync();

        return Ok(new
        {
            TotalRevenue = totalRevenue,
            TotalSales = totalSales,
            SalesByPharmacy = salesByPharmacy
        });
    }

    [HttpGet("stats/analytics")]
    public async Task<ActionResult<object>> GetAnalytics([FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        var query = _context.OtherPharmacies
            .Where(op => op.Status == "Completed")
            .Include(op => op.Medicine)
            .AsQueryable();

        if (startDate.HasValue)
        {
            query = query.Where(op => op.SaleDate >= startDate.Value);
        }

        if (endDate.HasValue)
        {
            query = query.Where(op => op.SaleDate <= endDate.Value);
        }

        var sales = await query.ToListAsync();

        // Overall Statistics
        var totalRevenue = sales.Sum(op => op.TotalAmount);
        var totalSales = sales.Count;
        var totalQuantity = sales.Sum(op => op.Quantity);
        var uniqueMedicines = sales.Select(op => op.MedicineId).Distinct().Count();
        var uniquePharmacies = sales.Select(op => op.PharmacyName).Distinct().Count();

        // Revenue by Pharmacy
        var revenueByPharmacy = sales
            .GroupBy(op => op.PharmacyName)
            .Select(g => new
            {
                PharmacyName = g.Key,
                TotalRevenue = g.Sum(op => op.TotalAmount),
                TotalSales = g.Count(),
                TotalQuantity = g.Sum(op => op.Quantity),
                AverageOrderValue = g.Average(op => op.TotalAmount)
            })
            .OrderByDescending(x => x.TotalRevenue)
            .ToList();

        // Revenue by Medicine
        var revenueByMedicine = sales
            .GroupBy(op => new { op.MedicineId, op.Medicine.Name })
            .Select(g => new
            {
                MedicineId = g.Key.MedicineId,
                MedicineName = g.Key.Name,
                TotalRevenue = g.Sum(op => op.TotalAmount),
                TotalQuantity = g.Sum(op => op.Quantity),
                TotalSales = g.Count(),
                AveragePrice = g.Average(op => op.UnitPrice)
            })
            .OrderByDescending(x => x.TotalRevenue)
            .ToList();

        // Revenue by Month
        var revenueByMonth = sales
            .GroupBy(op => new { Year = op.SaleDate.Year, Month = op.SaleDate.Month })
            .Select(g => new
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                MonthName = new DateTime(g.Key.Year, g.Key.Month, 1).ToString("MMM yyyy"),
                TotalRevenue = g.Sum(op => op.TotalAmount),
                TotalSales = g.Count(),
                TotalQuantity = g.Sum(op => op.Quantity)
            })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToList();

        // Top 10 Medicines by Quantity
        var topMedicinesByQuantity = revenueByMedicine
            .OrderByDescending(x => x.TotalQuantity)
            .Take(10)
            .ToList();

        // Top 10 Medicines by Revenue
        var topMedicinesByRevenue = revenueByMedicine
            .OrderByDescending(x => x.TotalRevenue)
            .Take(10)
            .ToList();

        return Ok(new
        {
            Overall = new
            {
                TotalRevenue = totalRevenue,
                TotalSales = totalSales,
                TotalQuantity = totalQuantity,
                UniqueMedicines = uniqueMedicines,
                UniquePharmacies = uniquePharmacies,
                AverageOrderValue = totalSales > 0 ? totalRevenue / totalSales : 0
            },
            RevenueByPharmacy = revenueByPharmacy,
            RevenueByMedicine = revenueByMedicine,
            RevenueByMonth = revenueByMonth,
            TopMedicinesByQuantity = topMedicinesByQuantity,
            TopMedicinesByRevenue = topMedicinesByRevenue
        });
    }
}

