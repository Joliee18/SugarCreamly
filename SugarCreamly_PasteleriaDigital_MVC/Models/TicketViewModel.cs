using System;
using System.ComponentModel.DataAnnotations;

namespace SugarCreamly_PasteleriaDigital_MVC.Models
{
    public class TicketViewModel
    {
        public string TicketId { get; set; } = string.Empty;
        public string OrderId { get; set; } = string.Empty;
        public decimal Subtotal { get; set; }
        public decimal Tax { get; set; }
        public decimal Total { get; set; }
        public DateTime IssueDate { get; set; } = DateTime.UtcNow;

        [Required(ErrorMessage = "El nombre es obligatorio.")]
        [MinLength(2, ErrorMessage = "El nombre debe tener al menos 2 caracteres.")]
        [RegularExpression(@"^[a-zA-ZáéíóúÁÉÍÓÚñÑ\s\.\-]+$", ErrorMessage = "El nombre solo puede contener letras, espacios, guiones y puntos.")]
        public string BuyerName { get; set; } = string.Empty;

        [Required(ErrorMessage = "El correo electrónico es obligatorio.")]
        [EmailAddress(ErrorMessage = "El correo electrónico no tiene un formato válido.")]
        [RegularExpression(@"^[a-zA-Z0-9._%+\-]+@[a-zA-Z0-9.\-]+\.[a-zA-Z]{2,}$", ErrorMessage = "El correo electrónico debe contener @ y un dominio válido (ej: @gmail.com).")]
        public string BuyerEmail { get; set; } = string.Empty;

        [Required(ErrorMessage = "El teléfono es obligatorio.")]
        [RegularExpression(@"^\d{10}$", ErrorMessage = "El teléfono debe contener exactamente 10 dígitos numéricos.")]
        public string BuyerPhone { get; set; } = string.Empty;

        [Required(ErrorMessage = "La dirección de entrega es obligatoria.")]
        [MinLength(5, ErrorMessage = "La dirección debe tener al menos 5 caracteres.")]
        public string BuyerAddress { get; set; } = string.Empty;
    }
}
