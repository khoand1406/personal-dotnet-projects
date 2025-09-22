using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using S3_S4_CientMVC.Models;
using System.Text.Json;

namespace S3_S4_CientMVC.Controllers
{
    public class ProductController : Controller
    {

        private string getGivenApiBaseUrl()
        {
            var config = new ConfigurationBuilder().AddJsonFile("appsettings.json").Build();
            string? baseUrl = config["GivenApiBaseUrl"];
            return baseUrl ?? string.Empty;
        }

        private readonly HttpClient _httpClient;

        public ProductController(HttpClient httpClient)
        {
            this._httpClient = httpClient;
        }
        public ActionResult Index()
        {
            return View();
        }

        // GET: ProductController/Details/5
        public async Task<ActionResult> Details(string id)
        {
            try
            {
                string baseUrl = getGivenApiBaseUrl();
                HttpResponseMessage response = await _httpClient.GetAsync($"{baseUrl}/{id}");
                string json = await response.Content.ReadAsStringAsync();
                var options = new JsonSerializerOptions { WriteIndented = true };
                Product? product = JsonSerializer.Deserialize<Product>(json, options);
                return product == null ? View(): View(product);
            }
            catch (Exception ex)
            {
                Console.Write(ex.ToString());
                string errorMessage = "Error occur! Please try again";
                ViewBag.ErrorMessage = errorMessage;
                return View();
            }
            
        }

        // GET: ProductController/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: ProductController/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ProductController/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: ProductController/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }

        // GET: ProductController/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: ProductController/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Delete(int id, IFormCollection collection)
        {
            try
            {
                return RedirectToAction(nameof(Index));
            }
            catch
            {
                return View();
            }
        }
    }
}
