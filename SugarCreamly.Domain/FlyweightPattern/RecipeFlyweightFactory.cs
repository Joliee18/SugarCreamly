using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.FlyweightPattern
{
    public class RecipeFlyweightFactory
    {
        private readonly ConcurrentDictionary<string, RecipeFlyweight> _cache = new();

        // loader: función que carga BaseRecipe desde DB (infraestructura)
        public RecipeFlyweight GetOrCreate(string recipeId, Func<BaseRecipe> loader)
        {
            return _cache.GetOrAdd(recipeId, id =>
            {
                var baseRecipe = loader() ?? throw new InvalidOperationException($"Recipe loader returned null for {id}");
                return new RecipeFlyweight(baseRecipe);
            });
        }

        public bool TryGet(string recipeId, out RecipeFlyweight? flyweight) => _cache.TryGetValue(recipeId, out flyweight);
    }
}
