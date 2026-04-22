using Microsoft.AspNetCore.Mvc;
using ProductAPIDemo.Data;
using ProductAPIDemo.Models;
using Microsoft.EntityFrameworkCore;

namespace ProductAPIDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public ProductsController(ApplicationDBContext context)
        {
            _context = context;
        }

        // GET: api/products - Retrieves all products with category and supplier info
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetAllProducts()
        {
            var productList = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .ToListAsync();
            return Ok(productList);
        }

        // GET: api/products/5 - Retrieves a single product by ID
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProductById(int id)
        {
            var product = await _context.Products
                .Include(p => p.Category)
                .Include(p => p.Supplier)
                .FirstOrDefaultAsync(p => p.ProductId == id);

            if (product == null)
                return NotFound(new { message = "No product found with that ID" });

            return Ok(product);
        }

        // POST: api/products - Adds a new product record
        [HttpPost]
        public async Task<ActionResult<Product>> AddProduct(Product product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Products.Add(product);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetProductById), new { id = product.ProductId }, product);
        }

        // PUT: api/products/1 - Updates an existing product record
        [HttpPut("{id}")]
        public async Task<IActionResult> EditProduct(int id, Product product)
        {
            if (id != product.ProductId)
                return BadRequest(new { message = "ID in URL does not match product ID" });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var productToUpdate = await _context.Products.FindAsync(id);
            if (productToUpdate == null)
                return NotFound(new { message = "Product does not exist" });

            productToUpdate.ProductName = product.ProductName;
            productToUpdate.ProductDescription = product.ProductDescription;
            productToUpdate.UnitPrice = product.UnitPrice;
            productToUpdate.StockQuantity = product.StockQuantity;
            productToUpdate.CategoryId = product.CategoryId;
            productToUpdate.SupplierId = product.SupplierId;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Product record updated" });
        }

        // DELETE: api/products/1 - Removes a product from the database
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveProduct(int id)
        {
            var productToDelete = await _context.Products.FindAsync(id);
            if (productToDelete == null)
                return NotFound(new { message = "Product does not exist" });

            _context.Products.Remove(productToDelete);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Product removed successfully" });
        }
    }
}
