using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UTS_IF133_1003240024.Data;
using UTS_IF133_1003240024.Entities;

namespace UTS_IF133_1003240024.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ProductsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/products
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await _context.Products
                .AsNoTracking()
                .ToListAsync();

            return Ok(products);
        }

        // GET: api/products/{id}
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Product>> GetProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);

            if (product is null)
            {
                return NotFound(new { message = $"Produk dengan ID {id} tidak ditemukan." });
            }

            return Ok(product);
        }

        // POST: api/products
        [HttpPost]
        public async Task<ActionResult<Product>> PostProduct(Product product)
        {
            var isDuplicateCode = await _context.Products
                .AnyAsync(p => p.Code == product.Code);

            if (isDuplicateCode)
            {
                return Conflict(new { message = $"Kode produk '{product.Code}' sudah terdaftar." });
            }

            product.Id = 0;
            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
        }

        // PUT: api/products/{id}
        [HttpPut("{id:int}")]
        public async Task<IActionResult> PutProduct(int id, Product product)
        {
            if (product.Id != 0 && id != product.Id)
            {
                return BadRequest(new { message = "ID pada URL tidak sesuai dengan ID pada body." });
            }

            var existingProduct = await _context.Products.FindAsync(id);
            if (existingProduct is null)
            {
                return NotFound(new { message = $"Produk dengan ID {id} tidak ditemukan." });
            }

            var isDuplicateCode = await _context.Products
                .AnyAsync(p => p.Code == product.Code && p.Id != id);

            if (isDuplicateCode)
            {
                return Conflict(new { message = $"Kode produk '{product.Code}' sudah digunakan produk lain." });
            }

            existingProduct.Code = product.Code;
            existingProduct.Name = product.Name;
            existingProduct.Price = product.Price;
            existingProduct.Stock = product.Stock;
            existingProduct.IsActive = product.IsActive;

            await _context.SaveChangesAsync();

            return NoContent();
        }

        // DELETE: api/products/{id}
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product is null)
            {
                return NotFound(new { message = $"Produk dengan ID {id} tidak ditemukan." });
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();

            return NoContent();
        }
    }
}