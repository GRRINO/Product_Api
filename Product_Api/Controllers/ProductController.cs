using Microsoft.AspNetCore.Mvc;
using Product_Api.Models;
using Product_Api.Services;

namespace Product_Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/Product
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var products = await _productService.GetAllAsync();
            return Ok(products);
        }

        // GET: api/Product/5
        [HttpGet("{productId}")]
        public async Task<IActionResult> GetById(int productId)
        {
            var product = await _productService.GetByIdAsync(productId);
            if (product == null) return NotFound("Product not found");
            return Ok(product);
        }

        // POST: api/Product
        [HttpPost]
        public async Task<IActionResult> Add([FromBody] tblProduct product)
        {
            await _productService.AddAsync(product);
            return Ok("Product added successfully");
        }

        // PUT: api/Product/5
        [HttpPut("{productId}")]
        public async Task<IActionResult> Update(int productId, [FromBody] tblProduct product)
        {
            var result = await _productService.UpdateAsync(productId, product);
            if (result == "Product not found") return NotFound(result);
            return Ok(result);
        }

        // DELETE: api/Product/5
        [HttpDelete("{productId}")]
        public async Task<IActionResult> Delete(int productId)
        {
            var result = await _productService.DeleteAsync(productId);
            if (!result) return NotFound("Product not found");
            return Ok("Product deleted successfully");
        }

        [HttpGet("page/{pageNumber}")]
        public async Task<IActionResult> GetPage(int pageNumber) { 
            var result = await _productService.GetPagedAsync(pageNumber);
            return Ok(result);
        }
    }
}
