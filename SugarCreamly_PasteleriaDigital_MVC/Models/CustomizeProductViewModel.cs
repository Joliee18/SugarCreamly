namespace SugarCreamly_PasteleriaDigital_MVC.Models
{
    public class CustomizeProductViewModel
    {
        #region
        // Producto base que se está personalizando
        public ProductViewModel Product { get; set; }

        // Ingredientes disponibles por categoría
        public List<IngredientViewModel> Bases { get; set; } = new List<IngredientViewModel>();
        public List<IngredientViewModel> Fillings { get; set; } = new List<IngredientViewModel>();
        public List<IngredientViewModel> Decorations { get; set; } = new List<IngredientViewModel>();
        public List<IngredientViewModel> Toppings { get; set; } = new List<IngredientViewModel>();

        // Ingredientes seleccionados por el usuario (IDs)
        public List<string> SelectedIngredientIds { get; set; } = new List<string>();


        // Precio total del pastel personalizado
        public decimal TotalPrice { get; set; }

        // Tiempo estimado de preparación en minutos
        public int PreparationTime { get; set; }
        #endregion

    }

}
