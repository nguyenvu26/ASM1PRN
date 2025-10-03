using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using System.Collections.Generic;
using ASM1232.Models;
using ASM1232.DTO;
using System;

namespace ASMFE.Services
{

    public class ProductApiClient
    {
        private readonly HttpClient _httpClient;

        public ProductApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Product>> GetProductsAsync()
            => await _httpClient.GetFromJsonAsync<List<Product>>("api/product");

        public async Task<Product> GetProductAsync(int id)
            => await _httpClient.GetFromJsonAsync<Product>($"api/product/{id}");

        public async Task<Product> CreateProductAsync(Product product)
        {
            var response = await _httpClient.PostAsJsonAsync("api/product", product);
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<Product>();
        }

        public async Task UpdateProductAsync(int id, ProductUpdateDto product)
        {
            var response = await _httpClient.PutAsJsonAsync($"api/Product/{id}", product);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteProductAsync(int id)
        {
            var response = await _httpClient.DeleteAsync($"api/product/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}

