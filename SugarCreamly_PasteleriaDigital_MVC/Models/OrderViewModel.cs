using System.ComponentModel.DataAnnotations;

namespace SugarCreamly_PasteleriaDigital_MVC.Models
{
    public class OrderViewModel
    {
        public string Id { get; set; }

        [Required(ErrorMessage = "El nombre del cliente es obligatorio.")]
        [MinLength(2, ErrorMessage = "El nombre debe tener al menos 2 caracteres.")]
        public string CustomerName { get; set; }

        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido.")]
        public string CustomerEmail { get; set; }

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "El teléfono debe contener exactamente 10 dígitos numéricos.")]
        public string CustomerPhone { get; set; }

        public decimal TotalPrice { get; set; }
        public string Status { get; set; }

        public List<string> ProductIds { get; set; } = new();
        public string CustomerId { get; set; }
        public string PaymentMethod { get; set; }
        public string Notes { get; set; }

    }
}
