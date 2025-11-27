using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.CompositePattern
{
    public interface IIngredientComponent
    {
        string Name { get; }
        decimal GetPrice(); // precio del componente
        int GetPreparationMinutes(); // tiempo de preparación
        IEnumerable<(string IngredientId, double Quantity)> GetRequiredIngredients();
    }
}
