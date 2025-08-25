using System.Net.Http;
using System.Net.Http.Json;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Restaurant.Services
{
    public class CategoryService
    {
        private readonly HttpClient _httpClient;

        public CategoryService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<CategoryDto>> GetAllCategoriesAsync()
        {
            // Adjust the endpoint as needed
            return await _httpClient.GetFromJsonAsync<List<CategoryDto>>("api/Category") ?? new List<CategoryDto>();
        }
    }
}