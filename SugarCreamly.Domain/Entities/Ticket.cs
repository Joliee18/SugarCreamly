using System;

namespace SugarCreamly.Domain.Entities
{
    public class Ticket
    {
        public string Id { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
        public decimal Tax { get; set; }
        public decimal Total { get; set; }
        public DateTime IssueDate { get; set; } = DateTime.UtcNow;
    }
}
