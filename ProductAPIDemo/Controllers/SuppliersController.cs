using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductAPIDemo.Data;
using ProductAPIDemo.Models;

namespace ProductAPIDemo.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SuppliersController : ControllerBase
    {
        private readonly ApplicationDBContext _context;

        public SuppliersController(ApplicationDBContext context)
        {
            _context = context;
        }

        // GET: api/suppliers
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Supplier>>> GetAllSuppliers()
        {
            var supplierList = await _context.Suppliers.ToListAsync();
            return Ok(supplierList);
        }

        // GET: api/suppliers/1
        [HttpGet("{id}")]
        public async Task<ActionResult<Supplier>> GetSupplierById(int id)
        {
            var supplier = await _context.Suppliers.FindAsync(id);
            if (supplier == null)
                return NotFound(new { message = "No supplier found with that ID" });

            return Ok(supplier);
        }

        // POST: api/suppliers
        [HttpPost]
        public async Task<ActionResult<Supplier>> AddSupplier(Supplier supplier)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _context.Suppliers.Add(supplier);
            await _context.SaveChangesAsync();
            return Ok(supplier);
        }

        // PUT: api/suppliers/1
        [HttpPut("{id}")]
        public async Task<IActionResult> EditSupplier(int id, Supplier supplier)
        {
            if (id != supplier.SupplierId)
                return BadRequest(new { message = "ID mismatch" });

            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var supplierToUpdate = await _context.Suppliers.FindAsync(id);
            if (supplierToUpdate == null)
                return NotFound(new { message = "Supplier does not exist" });

            supplierToUpdate.SupplierName = supplier.SupplierName;
            supplierToUpdate.SupplierAddress = supplier.SupplierAddress;
            supplierToUpdate.PhoneNumber = supplier.PhoneNumber;
            supplierToUpdate.EmailAddress = supplier.EmailAddress;

            await _context.SaveChangesAsync();
            return Ok(new { message = "Supplier updated" });
        }

        // DELETE: api/suppliers/1
        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveSupplier(int id)
        {
            var supplierToDelete = await _context.Suppliers.FindAsync(id);
            if (supplierToDelete == null)
                return NotFound(new { message = "Supplier does not exist" });

            _context.Suppliers.Remove(supplierToDelete);
            await _context.SaveChangesAsync();
            return Ok(new { message = "Supplier removed successfully" });
        }
    }
}
