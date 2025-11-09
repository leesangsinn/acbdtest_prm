using AutoMapper;
using BusinessObject.Models;
using DataAccess.DTO.Products;
using Microsoft.AspNetCore.Mvc;
using Repositories.Products;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eStoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductsController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IProductRepository _repository = new ProductRepository();

        public ProductsController(IMapper mapper)
        {
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts([FromQuery] decimal? priceFrom, [FromQuery] decimal? priceTo, [FromQuery] string? productName)
        {
            var products = await _repository.GetProductsAsync(priceFrom, priceTo, productName);
            return Ok(products);
        }



        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProductById(int id)
        {
            var product = await _repository.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            return Ok(product);
        }

        [HttpPost]
        public async Task<IActionResult> PostProduct(CreateProductRequest request)
        {
            var createProduct = _mapper.Map<Product>(request);
            await _repository.SaveProductAsync(createProduct);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            var product = await _repository.GetProductByIdAsync(id);
            if (product == null) return NotFound();
            await _repository.DeleteProductAsync(id);
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateProduct(int id, UpdateProductRequest request)
        {
            var existingProduct = await _repository.GetProductByIdAsync(id);
            if (existingProduct == null) return NotFound();

            var updateProduct = _mapper.Map<Product>(request);
            await _repository.UpdateProductAsync(updateProduct);
            return NoContent();
        }
    }
}
