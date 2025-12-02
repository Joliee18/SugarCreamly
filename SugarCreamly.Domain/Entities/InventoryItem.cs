using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SugarCreamly.Domain.Entities
{
    public class InventoryItem
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        // Normalmente este Id debe ser el same que Ingredient.Id o un FK
        public string IngredientId { get; set; } = string.Empty;
        public string IngredientName { get; set; } = string.Empty;
        public double Quantity { get; set; }

        public double MinimumStock { get; set; }

        public string Unit { get; set; } = "unidad";

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
}
