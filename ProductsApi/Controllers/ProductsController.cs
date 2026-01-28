using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductsApi.Data;
using ProductsApi.Dtos;
using ProductsApi.Models;

namespace ProductsApi.Controllers;

[ApiController]
[Route("api/products")]
public sealed class ProductsController : ControllerBase
{
    private readonly AppDbContext _db;
    public ProductsController(AppDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Product>>> GetAll(CancellationToken ct)
        => Ok(await _db.Products.AsNoTracking().OrderBy(p => p.Id).ToListAsync(ct));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Product>> GetById(int id, CancellationToken ct)
    {
        var item = await _db.Products.AsNoTracking().FirstOrDefaultAsync(p => p.Id == id, ct);
        return item is null
            ? NotFound(Problem(title: "Producto no encontrado", statusCode: 404))
            : Ok(item);
    }

    [HttpPost]
    public async Task<ActionResult<Product>> Create([FromBody] CreateProductRequest req, CancellationToken ct)
    {
        var entity = new Product
        {
            Name = req.Name.Trim(),
            Price = req.Price,
            Category = req.Category.Trim(),
        };

        _db.Products.Add(entity);
        await _db.SaveChangesAsync(ct);

        return CreatedAtAction(nameof(GetById), new { id = entity.Id }, entity);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<Product>> Update(int id, [FromBody] UpdateProductRequest req, CancellationToken ct)
    {
        var entity = await _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (entity is null) return NotFound(Problem(title: "Producto no encontrado", statusCode: 404));

        entity.Name = req.Name.Trim();
        entity.Price = req.Price;
        entity.Category = req.Category.Trim();

        await _db.SaveChangesAsync(ct);
        return Ok(entity);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        var entity = await _db.Products.FirstOrDefaultAsync(p => p.Id == id, ct);
        if (entity is null) return NotFound(Problem(title: "Producto no encontrado", statusCode: 404));

        _db.Products.Remove(entity);
        await _db.SaveChangesAsync(ct);
        return NoContent();
    }
}