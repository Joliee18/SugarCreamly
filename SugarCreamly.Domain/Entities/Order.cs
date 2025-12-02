using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SugarCreamly.Domain.Entities
{
    public class Order
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string CustomerId { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public string CustomerEmail { get; set; } = string.Empty;
        public string CustomerPhone { get; set; } = string.Empty;

        // Items: snapshot de cakes/productos pedidos
        public List<Cake> Items { get; set; } = new();
        public List<OrderItem> Item { get; set; } = new();

        public decimal TotalPrice { get; set; }

        public string Status { get; set; } = "Recibido";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? EstimatedReadyAt { get; set; }
    }
}
