using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Client
{
    internal class Product
    {
        public required string id { get; set; }

        public string? name { get; set; }= null;

        public JsonElement? data { get; set; } = null;


    }
}
