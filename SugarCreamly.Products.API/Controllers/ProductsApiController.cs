using Microsoft.AspNetCore.Mvc;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SugarCreamly.Products.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductsApiController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsApiController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/productsapi
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }

        // GET: api/productsapi/{id}
        [HttpGet("{id}")]
        public async Task<ActionResult<Product>> GetProduct(string id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        // GET: api/productsapi/ingredients
        [HttpGet("ingredients")]
        public async Task<ActionResult<IEnumerable<Ingredient>>> GetIngredients()
        {
            var ingredients = await _productService.GetAllIngredientsAsync();
            return Ok(ingredients);
        }

        // POST: api/productsapi/custom
        [HttpPost("custom")]
        public async Task<ActionResult<string>> CreateCustomizedProduct([FromBody] CustomProductRequest request)
        {
            if (request == null || string.IsNullOrEmpty(request.ProductId))
            {
                return BadRequest("Invalid customization request.");
            }

            try
            {
                var customizedProductId = await _productService.CreateCustomizedProductAsync(
                    request.ProductId,
                    request.SelectedIngredientIds ?? new List<string>()
                );
                return Ok(customizedProductId);
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"An error occurred during customization: {ex.Message}");
            }
        }
    }

    public class CustomProductRequest
    {
        public string ProductId { get; set; } = string.Empty;
        public List<string> SelectedIngredientIds { get; set; } = new();
    }
}
