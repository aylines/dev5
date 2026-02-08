using Microsoft.AspNetCore.Mvc;
using WebMVC_ClientApi.Models;

namespace WebMVC_ClientApi.Services
{
    public class ProduitApiClient
    {
        private readonly HttpClient _httpClient;
        public ProduitApiClient(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<IEnumerable<ProduitDto>?> GetAllAsync() 
        { 
            return await _httpClient.GetFromJsonAsync<IEnumerable<ProduitDto>>("api/produit"); 
        }
        public async Task<ProduitDto?> GetByIdAsync(int id) 
        { 
            var response = await _httpClient.GetAsync($"api/produit/{id}");
            if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
                return null; 
            response.EnsureSuccessStatusCode();
            return await response.Content.ReadFromJsonAsync<ProduitDto>(); 
        }

        public async Task<bool> CreateAsync(ProduitDto dto) 
        { 
            var response = await _httpClient.PostAsJsonAsync("api/produit", dto);
            return response.IsSuccessStatusCode; 
        }

        public async Task<bool> UpdateAsync(int id, ProduitDto dto) 
        {
            var response = await _httpClient.PutAsJsonAsync($"api/produit/{id}", dto); 
            return response.IsSuccessStatusCode; 
        }

        public async Task<bool> DeleteAsync(int id)
        { 
            var response = await _httpClient.DeleteAsync($"api/produit/{id}");
            return response.IsSuccessStatusCode; 
        }

       

    }
}
