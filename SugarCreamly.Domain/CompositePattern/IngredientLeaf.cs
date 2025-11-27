using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.CompositePattern
{
    public class IngredientLeaf:IIngredientComponent
    {
        public string Name { get; }
        private readonly decimal _price;
        private readonly int _prepMinutes;
        private readonly List<(string IngredientId, double Quantity)> _ingredients;

        public IngredientLeaf(string name, decimal price, int prepMinutes, IEnumerable<(string, double)> requiredIngredients)
        {
            Name = name;
            _price = price;
            _prepMinutes = prepMinutes;
            _ingredients = new List<(string, double)>(requiredIngredients);
        }

        public decimal GetPrice() => _price;

        public int GetPreparationMinutes() => _prepMinutes;

        public IEnumerable<(string IngredientId, double Quantity)> GetRequiredIngredients() => _ingredients;
    }
}
