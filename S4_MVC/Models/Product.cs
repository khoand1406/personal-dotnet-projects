using System.Text.Json;

namespace S4_MVC.Models
{
    public class Product
    {
        public string id { get; set; }

        public string ?name { get; set; }

        public JsonElement? data { get; set; }= null;
    }
}
