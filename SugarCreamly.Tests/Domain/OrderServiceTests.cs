using Moq;
using SugarCreamly.Domain.Entities;
using SugarCreamly.Domain.Interfaces;
using SugarCreamly.Domain.Services;
using Xunit;

namespace SugarCreamly.Tests.Domain
{
    public class OrderServiceTests
    {
        private readonly Mock<IOrderRepository> _mockOrders;
        private readonly Mock<IInventoryService> _mockInventory;
        private readonly Mock<IProductService> _mockProducts;
        private readonly OrderService _service;

        public OrderServiceTests()
        {
            _mockOrders = new Mock<IOrderRepository>();
            _mockInventory = new Mock<IInventoryService>();
            _mockProducts = new Mock<IProductService>();
            _service = new OrderService(_mockOrders.Object, _mockInventory.Object, _mockProducts.Object);
        }

        [Fact]
        public async Task CreateOrderAsync_CreatesOrderWithCorrectTotal()
        {
            var items = new List<OrderItem>
            {
                new() { ProductId = "P1", Name = "Pastel", Quantity = 2, UnitPrice = 100m },
                new() { ProductId = "P2", Name = "Cupcake", Quantity = 3, UnitPrice = 25m }
            };

            _mockProducts.Setup(p => p.GetProductByIdAsync("P1"))
                .ReturnsAsync(new Product { Id = "P1", PreparationTime = 30 });
            _mockProducts.Setup(p => p.GetProductByIdAsync("P2"))
                .ReturnsAsync(new Product { Id = "P2", PreparationTime = 15 });

            var result = await _service.CreateOrderAsync("C1", items, "Efectivo", " notas");

            Assert.Equal(275m, result.TotalPrice);
            Assert.Equal("Recibido", result.Status);
            Assert.Equal("C1", result.CustomerId);
            _mockOrders.Verify(r => r.CreateAsync(It.IsAny<Order>()), Times.Once);
        }

        [Fact]
        public async Task CreateOrderAsync_SetsInitialStatusToRecibido()
        {
            var items = new List<OrderItem>
            {
                new() { ProductId = "P1", Name = "Pastel", Quantity = 1, UnitPrice = 100m }
            };

            _mockProducts.Setup(p => p.GetProductByIdAsync("P1"))
                .ReturnsAsync(new Product { Id = "P1", PreparationTime = 30 });

            var result = await _service.CreateOrderAsync("C1", items, "Efectivo", "");

            Assert.Equal("Recibido", result.Status);
        }

        [Fact]
        public async Task GetTicketByIdAsync_ReturnsTicketWithCorrectTax()
        {
            var order = new Order { Id = "O1", TotalPrice = 100m };
            _mockOrders.Setup(r => r.GetByIdAsync("O1")).ReturnsAsync(order);

            var ticket = await _service.GetTicketByIdAsync("O1");

            Assert.NotNull(ticket);
            Assert.Equal(100m, ticket.Subtotal);
            Assert.Equal(16m, ticket.Tax);
            Assert.Equal(116m, ticket.Total);
        }

        [Fact]
        public async Task GetTicketByIdAsync_ReturnsNullForInvalidId()
        {
            _mockOrders.Setup(r => r.GetByIdAsync("INVALID")).ReturnsAsync((Order?)null);

            var ticket = await _service.GetTicketByIdAsync("INVALID");

            Assert.Null(ticket);
        }

        [Fact]
        public async Task GetTicketByIdAsync_ReturnsNullForEmptyId()
        {
            var ticket = await _service.GetTicketByIdAsync("");
            Assert.Null(ticket);
        }

        [Fact]
        public async Task UpdateStatusAsync_ThrowsForNonexistentOrder()
        {
            _mockOrders.Setup(r => r.GetByIdAsync("X")).ReturnsAsync((Order?)null);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.UpdateStatusAsync("X", "EnPreparacion"));
        }

        [Fact]
        public async Task UpdateStatusAsync_ThrowsForInvalidStatus()
        {
            var order = new Order { Id = "O1", Status = "Recibido" };
            _mockOrders.Setup(r => r.GetByIdAsync("O1")).ReturnsAsync(order);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.UpdateStatusAsync("O1", "Invalido"));
        }

        [Fact]
        public async Task UpdateStatusAsync_ThrowsForInvalidTransition()
        {
            var order = new Order { Id = "O1", Status = "Recibido" };
            _mockOrders.Setup(r => r.GetByIdAsync("O1")).ReturnsAsync(order);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.UpdateStatusAsync("O1", "Entregado"));
        }

        [Fact]
        public async Task UpdateStatusAsync_TransitionsRecibidoToEnPreparacion()
        {
            var order = new Order
            {
                Id = "O1",
                Status = "Recibido",
                Item = new List<OrderItem>
                {
                    new() { ProductId = "P1", Quantity = 1 }
                }
            };
            _mockOrders.Setup(r => r.GetByIdAsync("O1")).ReturnsAsync(order);
            _mockProducts.Setup(p => p.GetProductByIdAsync("P1"))
                .ReturnsAsync(new Product { Id = "P1", Ingredients = new List<Ingredient> { new() { Id = "I1" } } });
            _mockInventory.Setup(i => i.TryReserveIngredientsAsync(It.IsAny<IEnumerable<(string, double)>>()))
                .ReturnsAsync(new ConsumeResponse { Success = true });

            await _service.UpdateStatusAsync("O1", "EnPreparacion");

            Assert.Equal("EnPreparacion", order.Status);
            _mockOrders.Verify(r => r.UpdateAsync(order), Times.Once);
        }

        [Fact]
        public async Task UpdateStatusAsync_ThrowsWhenInventoryInsufficient()
        {
            var order = new Order
            {
                Id = "O1",
                Status = "Recibido",
                Item = new List<OrderItem>
                {
                    new() { ProductId = "P1", Quantity = 1 }
                }
            };
            _mockOrders.Setup(r => r.GetByIdAsync("O1")).ReturnsAsync(order);
            _mockProducts.Setup(p => p.GetProductByIdAsync("P1"))
                .ReturnsAsync(new Product { Id = "P1", Ingredients = new List<Ingredient> { new() { Id = "I1" } } });
            _mockInventory.Setup(i => i.TryReserveIngredientsAsync(It.IsAny<IEnumerable<(string, double)>>()))
                .ReturnsAsync(new ConsumeResponse { Success = false, Message = "Sin stock" });

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => _service.UpdateStatusAsync("O1", "EnPreparacion"));
        }
    }
}
