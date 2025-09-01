using OrderApiService.Models;
using System.Net.Http.Headers;

namespace OrderApiService.Services
{
    public class OrderService
    {
        private readonly HttpClient _httpClient;
        private readonly TokenService _tokenService;

        public OrderService(HttpClient httpClient, TokenService tokenService)
        {
            _httpClient = httpClient;
            _tokenService = tokenService;
        }

        public async Task<List<Order>> GetOrdersAsync()
        {
            var token = await _tokenService.GetTokenAsync();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

            var orders = await _httpClient.GetFromJsonAsync<List<Order>>("https://mockapi/orders");
            return orders;
        }
    }
}
