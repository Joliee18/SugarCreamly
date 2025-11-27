using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.Interfaces
{
    public interface IInventoryService
    {
        Task<bool> TryReserveIngredientsAsync(System.Collections.Generic.IEnumerable<(string ingredientId, double quantity)> requirements);
        Task ReplenishAsync(string ingredientId, double quantity);
    }
}
