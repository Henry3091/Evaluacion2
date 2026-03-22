using System.Text.Json;
using TallerPractico3_DogAPI.Models;

namespace TallerPractico3_DogAPI.Services
{
    public class DogService
    {
        private readonly HttpClient _httpClient;

        public DogService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Breed>> GetBreedsAsync(int page = 1, int limit = 10)
        {
            var response = await _httpClient.GetStringAsync("https://dogapi.dog/api/v2/breeds");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var result = JsonSerializer.Deserialize<DogApiResponse>(response, options);

            var breeds = result?.data ?? new List<Breed>();

            return breeds.Skip((page - 1) * limit).Take(limit).ToList();
        }

        public async Task<Breed> GetBreed(string id)
        {
            var response = await _httpClient.GetStringAsync("https://dogapi.dog/api/v2/breeds");

            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            };

            var result = JsonSerializer.Deserialize<DogApiResponse>(response, options);

            return result?.data.FirstOrDefault(b => b.id == id) ?? new Breed();
        }
    }
}