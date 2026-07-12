using System;

namespace SugarCreamly.Domain.Entities
{
    public class UserAccount
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Username { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string PasswordHash { get; set; } = string.Empty;
        public string Role { get; set; } = "Cliente"; // "Cliente" o "Trabajador"
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
