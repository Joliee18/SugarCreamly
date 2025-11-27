using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.FlyweightPattern
{
    public class BaseRecipe
    {
        public string Id { get; init; } = string.Empty;
        public string Name { get; init; } = string.Empty;
        public IReadOnlyDictionary<string, double> Ingredients { get; init; } = new Dictionary<string, double>();
        public int BasePrepMinutes { get; init; }
        public decimal EstimatedCost { get; init; }
    }
}
