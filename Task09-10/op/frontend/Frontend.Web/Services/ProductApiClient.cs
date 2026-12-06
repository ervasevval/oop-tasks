using System.Net.Http.Json;
using Frontend.Web.Models;
using System.Net;

namespace Frontend.Web.Services;

public class ProductApiClient
{
    private readonly HttpClient client;

    public ProductApiClient(HttpClient httpClient)
    {
        client = httpClient;
    }
    //api/products endpointine istek atıyor ve json formatındaki veriyi alıyor. bu veri product listesine dönüştürülüyor. yani backend tarafındaki product listesi frontend tarafına taşınıyor.
    //bu method async olarak çalışıyor. yani bu method çağrıldığında thread bloklanmıyor. bu sayede uygulama performansı artıyor. await keywordü ile async methodun tamamlanması bekleniyor. bu sayede methodun sonucu alınabiliyor.
    //deserialization işlemi yapılıyor. yani json formatındaki veri product listesine dönüştürülüyor. bu sayede frontend tarafında product listesi kullanılabiliyor.
    //serialization işlemi yapılıyor. yani product listesi json formatına dönüştürülüyor. bu sayede backend tarafına product listesi gönderilebiliyor.
    public async Task<List<Product>> GetAllAsync()
    {
        return await client.GetFromJsonAsync<List<Product>>("api/products")
            ?? new List<Product>();
    }

    public async Task<Product?> GetByIdAsync(int id)
    {
        using var response = await client.GetAsync($"api/products/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        response.EnsureSuccessStatusCode();
        return await response.Content.ReadFromJsonAsync<Product>();
    }

    public async Task<Product> CreateAsync(Product product)
    {
        using var response = await client.PostAsJsonAsync("api/products", product);
        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<Product>()
            ?? throw new HttpRequestException("The API returned no created product.");
    }

    public async Task<bool> UpdateAsync(int id, Product product)
    {
        using var response = await client.PutAsJsonAsync($"api/products/{id}", product);

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }
    public async Task<bool> DeleteAsync(int id)
    {
        using var response = await client.DeleteAsync($"api/products/{id}");

        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return false;
        }

        response.EnsureSuccessStatusCode();
        return true;
    }
    public async Task<List<Product>> SearchAsync(string query)
    {
        var encodedQuery = Uri.EscapeDataString(query);

        return await client.GetFromJsonAsync<List<Product>>(
            $"api/products/search?query={encodedQuery}")
            ?? new List<Product>();
    }
}