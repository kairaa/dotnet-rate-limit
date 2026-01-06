using Microsoft.AspNetCore.RateLimiting;
using System.Threading.RateLimiting;

var builder = WebApplication.CreateBuilder(args);

// Rate Limiter Servisinin Eklenmesi
builder.Services.AddRateLimiter(options =>
{
    // "BasicPolicy" adında bir kural tanımlıyoruz
    options.AddFixedWindowLimiter("BasicPolicy", opt =>
    {
        opt.Window = TimeSpan.FromMinutes(1); // 1 dakikalık pencere
        opt.PermitLimit = 10;                 // Maksimum 10 istek
        
        // Limit dolduğunda gelen istekleri reddet (QueueLimit = 0)
        // Eğer kuyruğa almak isterseniz değeri artırabilirsiniz.
        opt.QueueLimit = 0; 
        opt.QueueProcessingOrder = QueueProcessingOrder.OldestFirst;
    });

    // İsteğin reddedildiği durumda dönecek status code (Default: 503)
    // Standartlara uygun olması için 429 (Too Many Requests) yapıyoruz.
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
});

var app = builder.Build();

app.UseRateLimiter();

app.MapGet("/api/products", () => Results.Ok(new { Name = "Laptop", Price = 1500 }))
    .RequireRateLimiting("BasicPolicy");

app.Run();