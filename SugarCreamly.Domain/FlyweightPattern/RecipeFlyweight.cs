using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Domain.FlyweightPattern
{
    public class RecipeFlyweight
    {
        public BaseRecipe Recipe { get; }

        public RecipeFlyweight(BaseRecipe recipe)
        {
            Recipe = recipe;
        }
    }
}
