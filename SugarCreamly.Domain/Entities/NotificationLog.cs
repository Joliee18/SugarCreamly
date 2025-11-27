using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace SugarCreamly.Domain.Entities
{
    public class NotificationLog
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; }

        public string Channel { get; set; }         // Email o SMS
        public string Destination { get; set; }     // Correo o teléfono
        public string Message { get; set; }         // Contenido enviado

        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
