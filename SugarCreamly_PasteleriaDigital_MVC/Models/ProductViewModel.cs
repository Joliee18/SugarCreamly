namespace SugarCreamly_PasteleriaDigital_MVC.Models
{
    public class ProductViewModel
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public decimal BasePrice { get; set; }
        public string Description { get; set; }
        public IFormFile ImageFile { get; set; }

    }
}
