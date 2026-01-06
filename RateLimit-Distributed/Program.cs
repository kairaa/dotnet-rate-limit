using RateLimit_Distributed.Middlewares;
using StackExchange.Redis;

var builder = WebApplication.CreateBuilder(args);

var redisHost = Environment.GetEnvironmentVariable("REDIS_HOST") ?? "localhost";
var muxer = ConnectionMultiplexer.Connect($"{redisHost}:6379");

builder.Services.AddSingleton<IConnectionMultiplexer>(muxer);

builder.Services.AddScoped<IDatabase>(cfg => {
    var multiplexer = cfg.GetRequiredService<IConnectionMultiplexer>();
    return multiplexer.GetDatabase();
});

// --- 3. Middleware Kaydı ---
// IMiddleware implemente eden sınıfların DI container'a eklenmesi şarttır.
builder.Services.AddTransient<RedisRateLimitMiddleware>();

var app = builder.Build();

app.UseMiddleware<RedisRateLimitMiddleware>();

app.MapGet("/api/products", () => Results.Ok(new { Name = "Laptop", Price = 1500 }));

app.Run();