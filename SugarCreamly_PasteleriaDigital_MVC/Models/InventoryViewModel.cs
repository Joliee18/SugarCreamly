namespace SugarCreamly_PasteleriaDigital_MVC.Models
{
    public class InventoryViewModel
    {
        public string Id { get; set; }
        public string IngredientName { get; set; }
        public double Quantity { get; set; }
        public double MinimumStock { get; set; }
        public string Unit { get; set; }
    }
}
