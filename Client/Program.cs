using System.Text.Json;
using System.Net.Http.Headers;
using Client;
using System.Text;

internal class Program
{
    private static readonly HttpClient _httpClient = new HttpClient()
    {
        BaseAddress = new Uri("https://api.restful-api.dev/")
    };

    private static async Task Main(string[] args)
    {
        _httpClient.DefaultRequestHeaders.Accept.Add(
            new MediaTypeWithQualityHeaderValue("application/json"));

        Console.WriteLine("1. GET ALL OBJECTS - JSON");
        var result = await GetAllObjectAsync();
        Console.WriteLine(result);

        if (result != "error")
        {
            Console.WriteLine("A. Convert to Object - JSON");

            
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNameCaseInsensitive = true
            };

            var products = JsonSerializer.Deserialize<List<Client.Product>>(result, options);

            if (products != null)
            {
                
                string formatted = JsonSerializer.Serialize(products, options);
                Console.WriteLine(formatted);

                Console.WriteLine(new string('*', 48));
                Console.ReadKey();
            }
            else
            {
                Console.WriteLine("NULL Objects");
            }

            
            Console.WriteLine("2. GET SINGLE OBJECT INPUT - ID, OUTPUT - JSON: ");
            Console.Write("Enter Id: ");
            string? id = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(id))
            {
                string rawRecord = await GetObjectById(id);

                if (rawRecord != "error")
                {
                    Console.WriteLine("CONVERT TO OBJECT - PRODUCT");
                    var productRecord = JsonSerializer.Deserialize<Product>(rawRecord, options);
                    if (productRecord != null)
                    {
                        Console.WriteLine($"ProductId: {productRecord.id} Product Name: {productRecord.name} Data: {productRecord.data}");
                    }
                    else
                    {
                        Console.WriteLine("NULL");
                    }
                }
                else
                {
                    Console.WriteLine("Error GET single object.");
                }
                Console.WriteLine(new string('*', 40));
                Console.ReadKey();
            }

            
            Console.WriteLine("3. Add Object - INPUT JSON, OUTPUT: JSON CREATED OBJECT");
            var product = new
            {
                name = "IPhoneX Promax",
                data = new { price = "10.09", color = "white" }
            };
            string JsonProduct = JsonSerializer.Serialize(product);
            string createResult = await CreateNewObject(JsonProduct);
            if (createResult.Equals("error"))
            {
                Console.WriteLine("Error: " + createResult);
            }
            Console.WriteLine("Response: " + createResult);
            Console.WriteLine(new string('*', 40));
            Console.ReadKey();

            
            Console.WriteLine("4. UPDATE OBJECT - INPUT JSON, OUTPUT: UPDATED JSON OBJECT");
            Console.Write("Enter id: ");
            string? input = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(input))
            {
               
                var updateProduct = new
                {
                    name = "Updated",
                    data = new { price = "25.09", color = "red" }
                };
                string content = JsonSerializer.Serialize(updateProduct);
                string updateResult = await UpdateObject(input, content);

                if (updateResult.Equals("error"))
                {
                    Console.WriteLine("Error: " + updateResult);
                }
                else
                {
                    Console.WriteLine("Response: " + updateResult);
                }
                Console.WriteLine(new string('*', 40));
                Console.ReadKey();
            }

            Console.WriteLine("5. PATCH OBJECT - INPUT JSON, OUTPUT: UPDATED JSON OBJECT");
            Console.Write("Enter id to patch: ");
            string? patchId = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(patchId))
            {
                var patchProduct = new
                {
                    name = "Apple MacBook Pro 16 (Patched Name)"
                };
                string patchContent = JsonSerializer.Serialize(patchProduct);
                string patchResult = await PatchObject(patchId, patchContent);

                if (patchResult.Equals("error"))
                    Console.WriteLine("Error khi patch object.");
                else
                    Console.WriteLine("Response: " + patchResult);

                Console.WriteLine(new string('*', 40));
                Console.ReadKey();
            }

            Console.WriteLine("6. DELETE OBJECT");
            Console.Write("Enter id to delete: ");
            string? delId = Console.ReadLine();
            if (!string.IsNullOrWhiteSpace(delId))
            {
                string deleteResult = await DeleteObject(delId);

                if (deleteResult.Equals("error"))
                    Console.WriteLine("Error khi delete object.");
                else
                    Console.WriteLine("Response: " + deleteResult);

                Console.WriteLine(new string('*', 40));
                Console.ReadKey();
            }
        }
        else
        {
            Console.WriteLine("Error occurs");
        }
    }

    public async static Task<string> GetAllObjectAsync()
    {
        HttpResponseMessage response = await _httpClient.GetAsync("objects");
        string result = await response.Content.ReadAsStringAsync();
        Console.WriteLine($"GET STATUS: {response.StatusCode}");
        if (!response.IsSuccessStatusCode)
        {
            return "error";
        }
        return result;
    }

    
    public async static Task<string> GetObjectById(string id)
    {
        try
        {
            HttpResponseMessage response = await _httpClient.GetAsync($"objects/{id}");
            string result = await response.Content.ReadAsStringAsync();
            if (!response.IsSuccessStatusCode)
            {
                return "error";
            }
            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return "error";
        }
    }

    public async static Task<string> CreateNewObject(string createObject)
    {
        try
        {
            var content = new StringContent(createObject, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await _httpClient.PostAsync("objects", content);
            string result = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"3. CREATE OBJECT: {response.StatusCode} ");
            if (!response.IsSuccessStatusCode)
            {
                return "error";
            }
            return result;

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return "error";
        }
    }

    public async static Task<string> UpdateObject(string id, string updateObject)
    {
        try
        {
            var checkExist = await GetObjectById(id);
            if (string.IsNullOrEmpty(checkExist) || checkExist == "error")
            {
                Console.WriteLine("NOT FOUND OBJECT WITH ID: " + id);
                return "error";
            }

            var content = new StringContent(updateObject, Encoding.UTF8, "application/json");
            HttpResponseMessage response = await _httpClient.PutAsync($"objects/{id}", content);

            string result = await response.Content.ReadAsStringAsync();
            Console.WriteLine("Update Object By Id: " + id);
            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("Error: " + result);
                return "error";
            }
            return result;

        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return "error";
        }
    }

    public async static Task<string> PatchObject(string id, string jsonContent)
    {
        try
        {
            
            var request = new HttpRequestMessage(new HttpMethod("PATCH"), $"objects/{id}")
            {
                Content = new StringContent(jsonContent, Encoding.UTF8, "application/json")
            };

            HttpResponseMessage response = await _httpClient.SendAsync(request);
            string result = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"PATCH Object By Id: {id}");

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("Error: " + result);
                return "error";
            }

            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return "error";
        }
    }

    public async static Task<string> DeleteObject(string id)
    {
        try
        {
            HttpResponseMessage response = await _httpClient.DeleteAsync($"objects/{id}");
            string result = await response.Content.ReadAsStringAsync();
            Console.WriteLine($"DELETE Object By Id: {id}");

            if (!response.IsSuccessStatusCode)
            {
                Console.WriteLine("Error: " + result);
                return "error";
            }

            return result;
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
            return "error";
        }
    }
}
