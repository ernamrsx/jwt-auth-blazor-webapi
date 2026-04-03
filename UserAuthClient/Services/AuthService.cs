using System.Net.Http.Json;
using UserAuthClient.Models;

namespace UserAuthClient.Services
{
    public class AuthService
    {
        private readonly HttpClient _http;

        public AuthService(HttpClient http)
        {
            _http = http;
        }

        public async Task<bool> CheckUsername(string username)
        {
            return await _http.GetFromJsonAsync<bool>
                ($"https://localhost:7236/api/auth/check-username/{username}");
        }

        public async Task<string> Register(User user)
        {
            var response = await _http.PostAsJsonAsync("https://localhost:7236/api/auth/register", user);
            return await response.Content.ReadAsStringAsync();
        }

        public async Task<string> Login(User user)
        {
            var response = await _http.PostAsJsonAsync("https://localhost:7236/api/auth/login", user);

            if (!response.IsSuccessStatusCode)
            {
                return null; // ⬅️ inilah kuncinya
            }

            return await response.Content.ReadAsStringAsync();
        }
    }
}