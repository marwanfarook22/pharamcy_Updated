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
public class PharmaciesController : ControllerBase
{
    private readonly AppDbContext _context;

    public PharmaciesController(AppDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<PharmacyDto>>> GetPharmacies([FromQuery] bool? activeOnly)
    {
        var query = _context.Pharmacies.AsQueryable();

        if (activeOnly == true)
        {
            query = query.Where(p => p.IsActive);
        }

        var pharmacies = await query.OrderBy(p => p.Name).ToListAsync();

        var result = pharmacies.Select(p => new PharmacyDto
        {
            Id = p.Id,
            Name = p.Name,
            Email = p.Email,
            Phone = p.Phone,
            Address = p.Address,
            ContactPerson = p.ContactPerson,
            CreatedAt = p.CreatedAt,
            IsActive = p.IsActive,
            Notes = p.Notes,
            TotalSales = _context.OtherPharmacies.Count(op => op.PharmacyName == p.Name && op.Status == "Completed"),
            TotalRevenue = _context.OtherPharmacies
                .Where(op => op.PharmacyName == p.Name && op.Status == "Completed")
                .Sum(op => op.TotalAmount)
        }).ToList();

        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<PharmacyDto>> GetPharmacy(int id)
    {
        var pharmacy = await _context.Pharmacies.FindAsync(id);

        if (pharmacy == null)
        {
            return NotFound();
        }

        var result = new PharmacyDto
        {
            Id = pharmacy.Id,
            Name = pharmacy.Name,
            Email = pharmacy.Email,
            Phone = pharmacy.Phone,
            Address = pharmacy.Address,
            ContactPerson = pharmacy.ContactPerson,
            CreatedAt = pharmacy.CreatedAt,
            IsActive = pharmacy.IsActive,
            Notes = pharmacy.Notes,
            TotalSales = await _context.OtherPharmacies.CountAsync(op => op.PharmacyName == pharmacy.Name && op.Status == "Completed"),
            TotalRevenue = await _context.OtherPharmacies
                .Where(op => op.PharmacyName == pharmacy.Name && op.Status == "Completed")
                .SumAsync(op => op.TotalAmount)
        };

        return Ok(result);
    }

    [HttpPost]
    public async Task<ActionResult<PharmacyDto>> CreatePharmacy([FromBody] CreatePharmacyDto createDto)
    {
        // Check if pharmacy with same name already exists
        var existing = await _context.Pharmacies
            .FirstOrDefaultAsync(p => p.Name.ToLower() == createDto.Name.ToLower());

        if (existing != null)
        {
            return BadRequest(new { message = "A pharmacy with this name already exists" });
        }

        var pharmacy = new Pharmacy
        {
            Name = createDto.Name,
            Email = createDto.Email,
            Phone = createDto.Phone,
            Address = createDto.Address,
            ContactPerson = createDto.ContactPerson,
            IsActive = createDto.IsActive,
            Notes = createDto.Notes,
            CreatedAt = DateTime.UtcNow
        };

        _context.Pharmacies.Add(pharmacy);
        await _context.SaveChangesAsync();

        var result = new PharmacyDto
        {
            Id = pharmacy.Id,
            Name = pharmacy.Name,
            Email = pharmacy.Email,
            Phone = pharmacy.Phone,
            Address = pharmacy.Address,
            ContactPerson = pharmacy.ContactPerson,
            CreatedAt = pharmacy.CreatedAt,
            IsActive = pharmacy.IsActive,
            Notes = pharmacy.Notes,
            TotalSales = 0,
            TotalRevenue = 0
        };

        return CreatedAtAction(nameof(GetPharmacy), new { id = pharmacy.Id }, result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdatePharmacy(int id, [FromBody] UpdatePharmacyDto updateDto)
    {
        var pharmacy = await _context.Pharmacies.FindAsync(id);

        if (pharmacy == null)
        {
            return NotFound();
        }

        // Check if name change conflicts with existing pharmacy
        if (updateDto.Name != null && updateDto.Name.ToLower() != pharmacy.Name.ToLower())
        {
            var existing = await _context.Pharmacies
                .FirstOrDefaultAsync(p => p.Name.ToLower() == updateDto.Name.ToLower() && p.Id != id);

            if (existing != null)
            {
                return BadRequest(new { message = "A pharmacy with this name already exists" });
            }
        }

        if (updateDto.Name != null) pharmacy.Name = updateDto.Name;
        if (updateDto.Email != null) pharmacy.Email = updateDto.Email;
        if (updateDto.Phone != null) pharmacy.Phone = updateDto.Phone;
        if (updateDto.Address != null) pharmacy.Address = updateDto.Address;
        if (updateDto.ContactPerson != null) pharmacy.ContactPerson = updateDto.ContactPerson;
        if (updateDto.IsActive.HasValue) pharmacy.IsActive = updateDto.IsActive.Value;
        if (updateDto.Notes != null) pharmacy.Notes = updateDto.Notes;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePharmacy(int id)
    {
        var pharmacy = await _context.Pharmacies.FindAsync(id);

        if (pharmacy == null)
        {
            return NotFound();
        }

        // Check if there are any sales associated with this pharmacy
        var hasSales = await _context.OtherPharmacies
            .AnyAsync(op => op.PharmacyName == pharmacy.Name);

        if (hasSales)
        {
            return BadRequest(new { message = "Cannot delete pharmacy with existing sales. Deactivate it instead." });
        }

        _context.Pharmacies.Remove(pharmacy);
        await _context.SaveChangesAsync();

        return NoContent();
    }
}









