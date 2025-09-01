using OrderApiService.Models;

namespace OrderApiService.Services
{
    public class TokenService
    {
        private readonly HttpClient _httpClient;
        private TokenResponse _token;

        public TokenService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<string> GetTokenAsync()
        {
            if (_token != null && _token.ExpirationTime > DateTime.UtcNow.AddSeconds(30))
                return _token.access_token;

            var response = await _httpClient.PostAsync("https://mockapi/token", null);
            response.EnsureSuccessStatusCode();

            _token = await response.Content.ReadFromJsonAsync<TokenResponse>();
            _token.ExpirationTime = DateTime.UtcNow.AddSeconds(_token.expires_in);

            Console.WriteLine($"Yeni token alındı: {_token.access_token}");
            return _token.access_token;
        }
    }
}
