using DotNetTraining.Services;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace DotNetTraining.Controllers.v1
{
    [Route("api/products")]
    [ApiController]
    public class ProductController : ControllerBase
    {
       private readonly ProductService productService;

        public ProductController(ProductService productService)
        {
            this.productService = productService;
        }

        [HttpGet("getAllProduct")]
        public async Task<IActionResult> GetAllAsync()
        {
            var product = await productService.GetAllAsync();
            return Ok(product);
        }

        [HttpGet("{productId}")]
        public async Task<IActionResult> GetProductById(Guid productId)
        {
            return Ok(await productService.GetByIdAsync(productId));
        }
        [HttpPost("create")]
        public async Task<IActionResult> CreateProduct([FromBody] Entities.Product product)
        {
            var createdProduct = await productService.CreateAsync(product);
            return CreatedAtAction(nameof(GetProductById), new { id = createdProduct.Id }, createdProduct);
        }
        [HttpPut("{productId}")]
        public async Task<IActionResult> UpdateProduct(Guid productId, [FromBody] Entities.Product product)
        {
            var updatedProduct = await productService.UpdateAsync(productId, product);
            if (updatedProduct == null)
                return NotFound();
            return Ok(updatedProduct);
        }
        [HttpDelete("{productId}")]
        public IActionResult DeleteProduct(Guid productId)
        {
            var deleted = productService.Delete(productId);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}
