using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SugarCreamly.Domain.Entities
{
    public class Product
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Name { get; set; }
        public string Description { get; set; }
        public decimal BasePrice { get; set; }
        public List<Ingredient> Ingredients { get; set; } = new();
        public int PreparationTime { get; set; }

        // Componentes del Composite (capas, decoraciones, etc.)
        public IList<string> RecipeIds { get; set; } = new List<string>();

        public bool IsCustomizable { get; set; }
    }
}
