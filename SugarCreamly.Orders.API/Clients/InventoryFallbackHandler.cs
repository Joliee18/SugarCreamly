using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SugarCreamly.Domain.Entities;

namespace SugarCreamly.Orders.API.Clients
{
    public class InventoryFallbackHandler : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            try
            {
                return await base.SendAsync(request, cancellationToken);
            }
            catch (HttpRequestException)
            {
                return new HttpResponseMessage(HttpStatusCode.ServiceUnavailable)
                {
                    Content = new System.Net.Http.StringContent(
                        "{\"error\":\"Servicio de inventario no disponible. Operación diferida.\",\"fallback\":true}")
                };
            }
        }
    }

    public static class InventoryFallbackData
    {
        public static ConsumeResponse GetConsumeFallback() => new()
        {
            Success = false,
            Message = "Servicio de inventario no disponible. La reserva se diferirá hasta que el servicio se restaure.",
            FailedItems = new List<string> { "inventario-no-disponible" }
        };

        public static List<InventoryItem> GetDefaultInventory() => new()
        {
            new InventoryItem
            {
                IngredientId = "fallback-inv-1",
                IngredientName = "Inventario no disponible temporalmente",
                Quantity = 0,
                Unit = "N/A"
            }
        };
    }
}
