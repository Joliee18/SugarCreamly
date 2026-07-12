namespace SugarCreamly.Domain.Entities
{
    public class NotificationLog
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string Channel { get; set; }         // Email o SMS
        public string Destination { get; set; }     // Correo o teléfono
        public string Message { get; set; }         // Contenido enviado

        public DateTime SentAt { get; set; } = DateTime.UtcNow;
    }
}
