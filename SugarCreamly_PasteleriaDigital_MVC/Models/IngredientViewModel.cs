namespace SugarCreamly_PasteleriaDigital_MVC.Models
{
    public class IngredientViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public string Type { get; set; }     
        public decimal Price { get; set; }       // Precio individual
        public int PrepTime { get; set; }        // Tiempo de preparación de este ingrediente (min)        
        public string Category { get; set; }
    }
}
