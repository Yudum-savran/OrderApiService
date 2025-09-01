using OrderApiService.MockServer;
using OrderApiService.Services;

var builder = WebApplication.CreateBuilder(args);

var mockHandler = new MockApiHandler();
var httpClient = new HttpClient(mockHandler);

var tokenService = new TokenService(httpClient);
var orderService = new OrderService(httpClient, tokenService);
// 5 dakikada bir siparişleri çek
// 5 dakikada bir siparişleri çek
while (true)
{
    var orders = await orderService.GetOrdersAsync();
    Console.WriteLine($"Sipariş sayısı: {orders.Count}");
    foreach (var order in orders)
    {
        Console.WriteLine($"{order.Id} - {order.CustomerName} - {order.TotalAmount} - {order.Status}");
    }

    Console.WriteLine("5 dakika bekleniyor...");
    await Task.Delay(TimeSpan.FromMinutes(5));
}

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
