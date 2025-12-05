namespace SugarCreamly_PasteleriaDigital_MVC.Models
{
    public class TicketViewModel
    {        
            public string TicketId { get; set; }

            // Datos del producto
            public string ProductName { get; set; }
            public decimal TotalPrice { get; set; }
            public int PreparationTime { get; set; }
            public List<string> Ingredients { get; set; }

            // Datos del cliente
            public string BuyerName { get; set; }
            public string BuyerEmail { get; set; }
            public string BuyerPhone { get; set; }
            public string BuyerAddress { get; set; }        
    }
}
