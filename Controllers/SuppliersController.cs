using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using DropshippingAPI.Data;
using DropshippingAPI.Models;

[Route("api/[controller]")]
[ApiController]
public class SuppliersController : ControllerBase
{
    private readonly AppDbContext _context;

    public SuppliersController(AppDbContext context)
    {
        _context = context;
    }

    // GET: api/Suppliers
    [HttpGet]
    public async Task<ActionResult<IEnumerable<Supplier>>> GetSuppliers()
    {
        var suppliers = await _context.Suppliers
            .Include(s => s.Products)
            .ToListAsync();
        return Ok(suppliers);
    }

    // GET: api/Suppliers/5
    [HttpGet("{id}")]
    public async Task<ActionResult<Supplier>> GetSupplier(int id)
    {
        var supplier = await _context.Suppliers
            .Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (supplier == null)
        {
            return NotFound(new { message = "Supplier not found" });
        }

        return Ok(supplier);
    }

    // POST: api/Suppliers
    [HttpPost]
    public async Task<ActionResult<Supplier>> CreateSupplier(Supplier supplier)
    {
        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();

        return CreatedAtAction(nameof(GetSupplier), new { id = supplier.Id }, supplier);
    }

    // PUT: api/Suppliers/5
    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSupplier(int id, Supplier supplier)
    {
        if (id != supplier.Id)
        {
            return BadRequest(new { message = "ID mismatch" });
        }

        var existingSupplier = await _context.Suppliers.FindAsync(id);
        if (existingSupplier == null)
        {
            return NotFound(new { message = "Supplier not found" });
        }

        existingSupplier.Name = supplier.Name;
        existingSupplier.Email = supplier.Email;
        existingSupplier.Phone = supplier.Phone;
        existingSupplier.Address = supplier.Address;
        existingSupplier.Rating = supplier.Rating;

        await _context.SaveChangesAsync();

        return NoContent();
    }

    // DELETE: api/Suppliers/5
    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSupplier(int id)
    {
        var supplier = await _context.Suppliers
            .Include(s => s.Products)
            .FirstOrDefaultAsync(s => s.Id == id);

        if (supplier == null)
        {
            return NotFound(new { message = "Supplier not found" });
        }

        if (supplier.Products.Any())
        {
            return BadRequest(new { message = "Cannot delete supplier with existing products" });
        }

        _context.Suppliers.Remove(supplier);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    // PUT: api/Suppliers/5/rating
    [HttpPut("{id}/rating")]
    public async Task<IActionResult> UpdateSupplierRating(int id, [FromBody] double rating)
    {
        if (rating < 0 || rating > 5)
        {
            return BadRequest(new { message = "Rating must be between 0 and 5" });
        }

        var supplier = await _context.Suppliers.FindAsync(id);
        if (supplier == null)
        {
            return NotFound(new { message = "Supplier not found" });
        }

        supplier.Rating = rating;
        await _context.SaveChangesAsync();

        return Ok(new { message = "Rating updated successfully", rating = supplier.Rating });
    }
}

