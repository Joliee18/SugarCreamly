using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Entities
{
    public class Cake
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Name { get; set; } = string.Empty;

        // Lista de componentes (IDs o descripciones) que forman el pastel
        public List<string> ComponentIds { get; set; } = new();

        // Precio calculado al momento de crear (snapshot)
        public decimal Price { get; set; }

        // Tiempo estimado de preparación (minutos)
        public int PrepMinutes { get; set; }
    }
}
