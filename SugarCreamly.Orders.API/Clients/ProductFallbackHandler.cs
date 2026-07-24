using System;
using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using SugarCreamly.Domain.Entities;

namespace SugarCreamly.Orders.API.Clients
{
    public class ProductFallbackHandler : DelegatingHandler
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
                        "{\"error\":\"Servicio de productos no disponible. Usando datos de respaldo.\",\"fallback\":true}")
                };
            }
        }
    }

    public static class ProductFallbackData
    {
        public static Product GetDefaultProduct(string id) => new()
        {
            Id = id,
            Name = "Producto no disponible temporalmente",
            BasePrice = 0,
            Description = "El servicio de productos no está disponible. Intente más tarde.",
            PreparationTime = 0
        };

        public static List<Product> GetDefaultProducts() => new()
        {
            new Product
            {
                Id = "fallback-1",
                Name = "Pastel de Chocolate (Respaldo)",
                BasePrice = 350m,
                Description = "Servicio de productos temporalmente no disponible",
                PreparationTime = 120
            }
        };

        public static List<Ingredient> GetDefaultIngredients() => new()
        {
            new Ingredient
            {
                Id = "fallback-ing-1",
                Name = "Ingrediente no disponible",
                Type = "N/A",
                Category = "N/A"
            }
        };
    }
}
