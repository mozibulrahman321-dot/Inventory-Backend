using Inventory.API.Data;
using Inventory.API.Model;
using Microsoft.AspNetCore.Mvc;

namespace Inventory.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsController : ControllerBase
    {
        private readonly ProductRepositry _repository;

        public ProductsController(ProductRepositry repository)
        {
            _repository = repository;
        }

        // ----------------------------
        // GET: api/products
        // ----------------------------
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _repository.GetAllAsync();
            return Ok(products);
        }

        // ----------------------------
        // GET: api/products/{id}
        // ----------------------------
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _repository.GetByIdAsync(id);
            if (product == null)
                return NotFound();
            return Ok(product);
        }

        // ----------------------------
        // POST: api/products
        // ----------------------------
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] ProductModel product)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var newId = await _repository.AddAsync(product);
            product.ProductID = newId;

            return CreatedAtAction(nameof(GetById), new { id = newId }, product);
        }

        // ----------------------------
        // PUT: api/products/{id}
        // ----------------------------
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] ProductModel product)
        {
            if (id != product.ProductID)
                return BadRequest("ID mismatch");

            var success = await _repository.UpdateAsync(product);
            if (!success)
                return NotFound();

            return NoContent();
        }

        // ----------------------------
        // DELETE: api/products/{id}
        // ----------------------------
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var success = await _repository.DeleteAsync(id);
            if (!success)
                return NotFound();

            return NoContent();
        }
    }
}
