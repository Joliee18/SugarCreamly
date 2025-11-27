using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.CompositePattern
{
    public class IngredientComposite:IIngredientComponent
    {
        private readonly List<IIngredientComponent> _children = new();

        public string Name { get; }

        public IngredientComposite(string name)
        {
            Name = name;
        }

        public void Add(IIngredientComponent component) => _children.Add(component);
        public void Remove(IIngredientComponent component) => _children.Remove(component);

        public decimal GetPrice() => _children.Sum(c => c.GetPrice());

        public int GetPreparationMinutes() => _children.Sum(c => c.GetPreparationMinutes());

        public IEnumerable<(string IngredientId, double Quantity)> GetRequiredIngredients()
        {
            return _children.SelectMany(c => c.GetRequiredIngredients());
        }
    }
}
