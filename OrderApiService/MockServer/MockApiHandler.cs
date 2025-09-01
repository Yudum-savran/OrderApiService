
using System.Net;

namespace OrderApiService.MockServer
{
    public class MockApiHandler : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            HttpResponseMessage response;

            if (request.RequestUri.AbsoluteUri.EndsWith("/token"))
            {
                var token = new
                {
                    token_type = "Bearer",
                    expires_in = 3600,
                    access_token = "mocktoken123"
                };
                response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = JsonContent.Create(token)
                };
            }
            else if (request.RequestUri.AbsoluteUri.EndsWith("/orders"))
            {
                var orders = new[]
                {
                new { Id = 1, CustomerName = "Ahmet", OrderDate = DateTime.Now, TotalAmount = 100, Status = "Pending" },
                new { Id = 2, CustomerName = "Mehmet", OrderDate = DateTime.Now, TotalAmount = 200, Status = "Completed" }
            };
                response = new HttpResponseMessage(HttpStatusCode.OK)
                {
                    Content = JsonContent.Create(orders)
                };
            }
            else
            {
                response = new HttpResponseMessage(HttpStatusCode.NotFound);
            }

            return Task.FromResult(response);
        }
    }
}
