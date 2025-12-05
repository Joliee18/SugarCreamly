using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Entities
{
    public  class Ticket
    {
        public string Id { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal TotalPrice { get; set; }
        public int PreparationTime { get; set; } // minutos (estimado)
        //public List<string> Ingredients { get; set; } = new List<string>();        
        public List<string> Items { get; set; } = new();
    }
}
