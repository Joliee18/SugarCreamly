using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SugarCreamly.Infrastructure.Configuration
{
    public class MongoSettings
    {
        public string ConnectionString { get; set; } = string.Empty;
        public string Database {  get; set; } = string.Empty;
    }
}
