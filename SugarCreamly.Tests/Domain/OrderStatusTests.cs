using SugarCreamly.Domain.Entities;
using Xunit;

namespace SugarCreamly.Tests.Domain
{
    public class OrderStatusTests
    {
        [Theory]
        [InlineData("Recibido")]
        [InlineData("EnPreparacion")]
        [InlineData("Listo")]
        [InlineData("Entregado")]
        [InlineData("Cancelado")]
        public void IsValid_ReturnsTrueForValidStatuses(string status)
        {
            Assert.True(OrderStatus.IsValid(status));
        }

        [Theory]
        [InlineData("")]
        [InlineData("Invalido")]
        [InlineData("pendiente")]
        [InlineData("ENTREGADO")]
        public void IsValid_ReturnsFalseForInvalidStatus(string status)
        {
            Assert.False(OrderStatus.IsValid(status));
        }

        [Fact]
        public void CanTransition_RecibidoToEnPreparacion_ReturnsTrue()
        {
            Assert.True(OrderStatus.CanTransition("Recibido", "EnPreparacion"));
        }

        [Fact]
        public void CanTransition_RecibidoToCancelado_ReturnsTrue()
        {
            Assert.True(OrderStatus.CanTransition("Recibido", "Cancelado"));
        }

        [Fact]
        public void CanTransition_RecibidoToListo_ReturnsFalse()
        {
            Assert.False(OrderStatus.CanTransition("Recibido", "Listo"));
        }

        [Fact]
        public void CanTransition_RecibidoToEntregado_ReturnsFalse()
        {
            Assert.False(OrderStatus.CanTransition("Recibido", "Entregado"));
        }

        [Fact]
        public void CanTransition_EnPreparacionToListo_ReturnsTrue()
        {
            Assert.True(OrderStatus.CanTransition("EnPreparacion", "Listo"));
        }

        [Fact]
        public void CanTransition_EnPreparacionToCancelado_ReturnsTrue()
        {
            Assert.True(OrderStatus.CanTransition("EnPreparacion", "Cancelado"));
        }

        [Fact]
        public void CanTransition_EnPreparacionToEntregado_ReturnsFalse()
        {
            Assert.False(OrderStatus.CanTransition("EnPreparacion", "Entregado"));
        }

        [Fact]
        public void CanTransition_ListoToEntregado_ReturnsTrue()
        {
            Assert.True(OrderStatus.CanTransition("Listo", "Entregado"));
        }

        [Fact]
        public void CanTransition_ListoToCancelado_ReturnsFalse()
        {
            Assert.False(OrderStatus.CanTransition("Listo", "Cancelado"));
        }

        [Fact]
        public void CanTransition_EntregadoToAny_ReturnsFalse()
        {
            Assert.False(OrderStatus.CanTransition("Entregado", "Recibido"));
            Assert.False(OrderStatus.CanTransition("Entregado", "EnPreparacion"));
            Assert.False(OrderStatus.CanTransition("Entregado", "Listo"));
            Assert.False(OrderStatus.CanTransition("Entregado", "Cancelado"));
        }

        [Fact]
        public void CanTransition_CanceladoToAny_ReturnsFalse()
        {
            Assert.False(OrderStatus.CanTransition("Cancelado", "Recibido"));
            Assert.False(OrderStatus.CanTransition("Cancelado", "EnPreparacion"));
            Assert.False(OrderStatus.CanTransition("Cancelado", "Listo"));
            Assert.False(OrderStatus.CanTransition("Cancelado", "Entregado"));
        }

        [Fact]
        public void GetAllowedTransitions_Recibido_ReturnsEnPreparacionAndCancelado()
        {
            var transitions = OrderStatus.GetAllowedTransitions("Recibido");
            Assert.Equal(2, transitions.Count);
            Assert.Contains("EnPreparacion", transitions);
            Assert.Contains("Cancelado", transitions);
        }

        [Fact]
        public void GetAllowedTransitions_Entregado_ReturnsEmpty()
        {
            var transitions = OrderStatus.GetAllowedTransitions("Entregado");
            Assert.Empty(transitions);
        }

        [Fact]
        public void GetAllowedTransitions_InvalidStatus_ReturnsEmpty()
        {
            var transitions = OrderStatus.GetAllowedTransitions("Invalido");
            Assert.Empty(transitions);
        }
    }
}
