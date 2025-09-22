using System.Text.Json;

namespace S3_S4_CientMVC.Models
{
    public class Product
    {
        public string id { get; set; }

        public string ?name { get; set; }

        public JsonElement ?data {  get; set; } = null;
    }
}
