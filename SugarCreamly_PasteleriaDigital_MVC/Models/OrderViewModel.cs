using System.ComponentModel.DataAnnotations;

namespace SugarCreamly_PasteleriaDigital_MVC.Models
{
    public class OrderViewModel
    {
        public string Id { get; set; }

        [Required] public string CustomerName { get; set; }
        [Required] public string CustomerEmail { get; set; }
        [Required] public string CustomerPhone { get; set; }

        public decimal TotalPrice { get; set; }
        public string Status { get; set; }

        public List<string> ProductIds { get; set; } = new();
        public string CustomerId { get; set; }
        public string PaymentMethod { get; set; }
        public string Notes { get; set; }

    }
}
