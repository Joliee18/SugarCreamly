using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SugarCreamly.Domain.Entities
{
    public class Recipe
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Name { get; set; } = string.Empty;

        // Ingredientes: key = ingredientId, value = cantidad (en la unidad del ingredient)
        public Dictionary<string, double> Ingredients { get; set; } = new();

        // Tiempo base de preparación (minutos)
        public int BasePrepMinutes { get; set; }

        // Costo estimado de la receta (sumatoria de ingredientes * costo)
        public decimal EstimatedCost { get; set; }
    }
}
