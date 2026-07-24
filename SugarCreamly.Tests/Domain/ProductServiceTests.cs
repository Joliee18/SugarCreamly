using Moq;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Domain.Services;
using Xunit;

namespace SugarCreamly.Tests.Domain
{
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _mockProducts;
        private readonly Mock<IRecipeRepository> _mockRecipes;
        private readonly Mock<IIngredientRepository> _mockIngredients;
        private readonly ProductService _service;

        public ProductServiceTests()
        {
            _mockProducts = new Mock<IProductRepository>();
            _mockRecipes = new Mock<IRecipeRepository>();
            _mockIngredients = new Mock<IIngredientRepository>();
            _service = new ProductService(_mockProducts.Object, _mockRecipes.Object, _mockIngredients.Object);
        }

        [Fact]
        public async Task GetAllProductsAsync_ReturnsProducts()
        {
            var products = new List<Product>
            {
                new() { Id = "P1", Name = "Pastel" },
                new() { Id = "P2", Name = "Cupcake" }
            };
            _mockProducts.Setup(r => r.GetAllAsync()).ReturnsAsync(products);

            var result = await _service.GetAllProductsAsync();

            Assert.Equal(2, result.Count);
        }

        [Fact]
        public async Task GetProductByIdAsync_ReturnsProduct()
        {
            var product = new Product { Id = "P1", Name = "Pastel", BasePrice = 100m };
            _mockProducts.Setup(r => r.GetByIdAsync("P1")).ReturnsAsync(product);

            var result = await _service.GetProductByIdAsync("P1");

            Assert.NotNull(result);
            Assert.Equal("Pastel", result.Name);
            Assert.Equal(100m, result.BasePrice);
        }

        [Fact]
        public async Task GetProductByIdAsync_ReturnsNullForInvalidId()
        {
            _mockProducts.Setup(r => r.GetByIdAsync("X")).ReturnsAsync((Product?)null);

            var result = await _service.GetProductByIdAsync("X");

            Assert.Null(result);
        }

        [Fact]
        public async Task CreateCustomizedProductAsync_CreatesProductWithCorrectPrice()
        {
            var baseProduct = new Product { Id = "P1", Name = "Pastel", BasePrice = 100m };
            var ingredients = new List<Ingredient>
            {
                new() { Id = "I1", Name = "Chocolate", Price = 20m, PrepTime = 10 },
                new() { Id = "I2", Name = "Fresa", Price = 15m, PrepTime = 5 }
            };

            _mockProducts.Setup(r => r.GetByIdAsync("P1")).ReturnsAsync(baseProduct);
            _mockIngredients.Setup(r => r.GetByIdsAsync(It.IsAny<List<string>>())).ReturnsAsync(ingredients);

            var resultId = await _service.CreateCustomizedProductAsync("P1", new List<string> { "I1", "I2" });

            Assert.NotNull(resultId);
            _mockProducts.Verify(r => r.CreateAsync(It.Is<Product>(p =>
                p.BasePrice == 135m &&
                p.Name == "Pastel Personalizado" &&
                p.PreparationTime == 15
            )), Times.Once);
        }

        [Fact]
        public async Task CreateCustomizedProductAsync_ThrowsForInvalidProductId()
        {
            _mockProducts.Setup(r => r.GetByIdAsync("X")).ReturnsAsync((Product?)null);

            await Assert.ThrowsAsync<Exception>(
                () => _service.CreateCustomizedProductAsync("X", new List<string>()));
        }
    }
}
