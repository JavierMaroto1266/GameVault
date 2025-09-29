

using System.Net.Http;
using System.Net.Http.Json;
using GameVault.UI.Models;

namespace GameVault.UI.Services
{
    public class UserService
    {
        private readonly HttpClient _http;

        public UserService(HttpClient http)
        {
            _http = http;
        }

        public async Task<List<User>> GetUsersAsync()
        {
            return await _http.GetFromJsonAsync<List<User>>("api/users") ?? new List<User>();
        }

        public async Task AddUserAsync(User user)
        {
            var response = await _http.PostAsJsonAsync("api/users", user);
            response.EnsureSuccessStatusCode();
        }


        public async Task UpdateUserAsync(User user)
        {
            var response = await _http.PutAsJsonAsync($"api/users/{user.UserId}", user);
            response.EnsureSuccessStatusCode();
        }

        public async Task DeleteUserAsync(int id)
        {
            var response = await _http.DeleteAsync($"api/users/{id}");
            response.EnsureSuccessStatusCode();
        }
    }
}