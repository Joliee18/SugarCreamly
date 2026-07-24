using System.ComponentModel.DataAnnotations;

namespace SugarCreamly_PasteleriaDigital_MVC.Models
{
    public class InventoryViewModel
    {
        public string Id { get; set; }
        public string IngredientName { get; set; }

        [Required(ErrorMessage = "La cantidad es obligatoria.")]
        [Range(0, 999999, ErrorMessage = "La cantidad debe ser un número mayor o igual a 0.")]
        public double Quantity { get; set; }

        [Required(ErrorMessage = "El stock mínimo es obligatorio.")]
        [Range(0, 999999, ErrorMessage = "El stock mínimo debe ser un número mayor o igual a 0.")]
        public double MinimumStock { get; set; }

        public string Unit { get; set; }
    }
}
