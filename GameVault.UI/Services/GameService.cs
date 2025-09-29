using System.Net.Http;
using System.Net.Http.Json;
using GameVault.UI.Models;

namespace GameVault.UI.Services
{
    public class GameService
    {
        private readonly HttpClient _http;

        public GameService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<Game>> GetGamesAsync()
        {
            try
            {
                var response = await _http.GetAsync("api/games");
                var content = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"API Response: {content}");

                return await _http.GetFromJsonAsync<List<Game>>("api/games") ?? new List<Game>();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"API Error: {ex.Message}");
                return new List<Game>();
            }
        }

        public async Task AddGameAsync(Game game)
        {
            Console.WriteLine($"Sending game to API: {System.Text.Json.JsonSerializer.Serialize(game)}");
            var response = await _http.PostAsJsonAsync("api/games", game);
            Console.WriteLine($"API Response: {response.StatusCode}");
            response.EnsureSuccessStatusCode();
        }

        public async Task UpdateGameAsync(Game game)
        {
            var response = await _http.PutAsJsonAsync($"api/games/{game.gameId}", game);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteGameAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/games/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}