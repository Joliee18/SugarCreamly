using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SugarCreamly.Products.API.Controllers
{
    [ApiController]
    [Route("api/products")]
    [Authorize]
    public class ProductsApiController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductsApiController(IProductService productService)
        {
            _productService = productService;
        }

        // GET: api/products
        [HttpGet]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var products = await _productService.GetAllProductsAsync();
            return Ok(products);
        }

        // GET: api/products/{id}
        [HttpGet("{id}")]
        [AllowAnonymous]
        public async Task<ActionResult<Product>> GetProduct(string id)
        {
            var product = await _productService.GetProductByIdAsync(id);
            if (product == null)
            {
                return NotFound();
            }
            return Ok(product);
        }

        // GET: api/products/ingredients
        [HttpGet("ingredients")]
        [AllowAnonymous]
        public async Task<ActionResult<IEnumerable<Ingredient>>> GetIngredients()
        {
            var ingredients = await _productService.GetAllIngredientsAsync();
            return Ok(ingredients);
        }

        // POST: api/products/custom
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
