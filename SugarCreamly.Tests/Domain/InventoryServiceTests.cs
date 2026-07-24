using Moq;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Domain.Services;
using Xunit;

namespace SugarCreamly.Tests.Domain
{
    public class InventoryServiceTests
    {
        private readonly Mock<IInventoryRepository> _mockInventoryRepo;
        private readonly Mock<INotificationService> _mockNotification;
        private readonly InventoryService _service;

        public InventoryServiceTests()
        {
            _mockInventoryRepo = new Mock<IInventoryRepository>();
            _mockNotification = new Mock<INotificationService>();
            _service = new InventoryService(_mockInventoryRepo.Object, _mockNotification.Object);
        }

        [Fact]
        public async Task TryReserveIngredientsAsync_SuccessWhenSufficientStock()
        {
            var item = new InventoryItem { IngredientId = "I1", IngredientName = "Chocolate", Quantity = 10, MinimumStock = 2, Unit = "kg" };
            _mockInventoryRepo.Setup(r => r.GetByIngredientIdAsync("I1")).ReturnsAsync(item);

            var result = await _service.TryReserveIngredientsAsync(new[] { ("I1", 3.0) });

            Assert.True(result.Success);
            Assert.Equal(7, item.Quantity);
            Assert.Single(result.ConsumedItems);
            _mockInventoryRepo.Verify(r => r.UpdateAsync(item), Times.Once);
        }

        [Fact]
        public async Task TryReserveIngredientsAsync_FailsWhenInsufficientStock()
        {
            var item = new InventoryItem { IngredientId = "I1", IngredientName = "Chocolate", Quantity = 2, MinimumStock = 1, Unit = "kg" };
            _mockInventoryRepo.Setup(r => r.GetByIngredientIdAsync("I1")).ReturnsAsync(item);

            var result = await _service.TryReserveIngredientsAsync(new[] { ("I1", 5.0) });

            Assert.False(result.Success);
            Assert.Contains("I1", result.FailedItems);
            Assert.Contains("insuficientes", result.Message);
        }

        [Fact]
        public async Task TryReserveIngredientsAsync_FailsWhenItemNotFound()
        {
            _mockInventoryRepo.Setup(r => r.GetByIngredientIdAsync("X")).ReturnsAsync((InventoryItem?)null);

            var result = await _service.TryReserveIngredientsAsync(new[] { ("X", 1.0) });

            Assert.False(result.Success);
            Assert.Contains("X", result.FailedItems);
        }

        [Fact]
        public async Task TryReserveIngredientsAsync_DecrementsStock()
        {
            var item = new InventoryItem { IngredientId = "I1", IngredientName = "Harina", Quantity = 20, MinimumStock = 5, Unit = "kg" };
            _mockInventoryRepo.Setup(r => r.GetByIngredientIdAsync("I1")).ReturnsAsync(item);

            await _service.TryReserveIngredientsAsync(new[] { ("I1", 3.0) });

            Assert.Equal(17, item.Quantity);
        }

        [Fact]
        public async Task TryReserveIngredientsAsync_MultipleItems()
        {
            var item1 = new InventoryItem { IngredientId = "I1", IngredientName = "Chocolate", Quantity = 10, MinimumStock = 2, Unit = "kg" };
            var item2 = new InventoryItem { IngredientId = "I2", IngredientName = "Harina", Quantity = 15, MinimumStock = 3, Unit = "kg" };
            _mockInventoryRepo.Setup(r => r.GetByIngredientIdAsync("I1")).ReturnsAsync(item1);
            _mockInventoryRepo.Setup(r => r.GetByIngredientIdAsync("I2")).ReturnsAsync(item2);

            var result = await _service.TryReserveIngredientsAsync(new[] { ("I1", 2.0), ("I2", 4.0) });

            Assert.True(result.Success);
            Assert.Equal(2, result.ConsumedItems.Count);
            Assert.Equal(8, item1.Quantity);
            Assert.Equal(11, item2.Quantity);
        }

        [Fact]
        public async Task ReplenishAsync_CreatesNewItemWhenNotExists()
        {
            _mockInventoryRepo.Setup(r => r.GetByIngredientIdAsync("I1")).ReturnsAsync((InventoryItem?)null);

            await _service.ReplenishAsync("I1", 10.0);

            _mockInventoryRepo.Verify(r => r.CreateAsync(It.Is<InventoryItem>(i =>
                i.IngredientId == "I1" && i.Quantity == 10.0
            )), Times.Once);
        }

        [Fact]
        public async Task ReplenishAsync_IncrementsExistingItem()
        {
            var item = new InventoryItem { IngredientId = "I1", Quantity = 5 };
            _mockInventoryRepo.Setup(r => r.GetByIngredientIdAsync("I1")).ReturnsAsync(item);

            await _service.ReplenishAsync("I1", 10.0);

            Assert.Equal(15, item.Quantity);
            _mockInventoryRepo.Verify(r => r.UpdateAsync(item), Times.Once);
        }
    }
}
