using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Entities
{
    public class Ingredient
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Name { get; set; } = string.Empty;

        // Unidad (kg, g, unidad)
        public string Unit { get; set; } = "unidad";

        // Cantidad disponible (en la unidad indicada)
        public double QuantityAvailable { get; set; }

        // Umbral mínimo para alertas
        public double MinThreshold { get; set; }

        // Costo por unidad
        public decimal CostPerUnit { get; set; }

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        public string Category { get; set; }

        // Opcional pero recomendable
        public decimal Price { get; set; }

        public int PrepTime { get; set; }
        public string Type { get; set; }

    }
}
