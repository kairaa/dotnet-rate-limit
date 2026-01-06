using StackExchange.Redis;

namespace RateLimit_Distributed.Middlewares;

public class RedisRateLimitMiddleware : IMiddleware
{
    private readonly IDatabase _Database;

    public RedisRateLimitMiddleware(IDatabase database)
    {
        _Database = database;
    }

    public async Task InvokeAsync(HttpContext context, RequestDelegate next)
    {
        // 1. Kullanıcıya özel benzersiz bir Key oluştur
        var userId = context.User.Identity?.Name ?? context.Connection.RemoteIpAddress.ToString();
        var redisKey = $"ratelimit:{userId}";
        var limit = 10;
        var window = TimeSpan.FromMinutes(10);

        // 2. Redis'teki sayacı 1 artır (Atomik İşlem)
        // StringIncrementAsync metodu, artış sonrası oluşan yeni değeri döner.
        var currentCount = await _Database.StringIncrementAsync(redisKey);

        // 3. Eğer sayaç yeni oluştuysa (değer 1 ise), süresini ayarla
        if (currentCount == 1)
        {
            await _Database.KeyExpireAsync(redisKey, window);
        }

        // 4. Limiti kontrol et
        if (currentCount > limit) 
        {
            // Limit aşıldı!
            context.Response.StatusCode = 429;
            context.Response.Headers.RetryAfter = window.TotalSeconds.ToString();
            await context.Response.WriteAsync("Limiti aştınız.");
            return;
        }

        // Limit aşılmadıysa işlem devam etsin
        await next(context);
    }
}