using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SparkleECom.Api.Ecom;

namespace SparkleECom.Api.Webhooks;

public class WebhookService
{
    private readonly EcomDbContext _db;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<WebhookService> _logger;

    public WebhookService(EcomDbContext db, IHttpClientFactory httpClientFactory, ILogger<WebhookService> logger)
    {
        _db = db;
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task PublishAsync(string clientCode, string eventName, object payload)
    {
        var client = (clientCode ?? "").Trim().ToUpperInvariant();
        var json = JsonSerializer.Serialize(payload, new JsonSerializerOptions { PropertyNamingPolicy = null });
        var hooks = await _db.WebhookSubscriptions.AsNoTracking()
            .Where(x => x.ClientCode == client && x.IsActive && (x.EventName == eventName || x.EventName == "*"))
            .ToListAsync();

        foreach (var hook in hooks)
        {
            int? status = null;
            var success = false;
            try
            {
                var clientHttp = _httpClientFactory.CreateClient("Webhooks");
                var request = new HttpRequestMessage(HttpMethod.Post, hook.TargetUrl)
                {
                    Content = new StringContent(json, Encoding.UTF8, "application/json")
                };
                request.Headers.TryAddWithoutValidation("X-Sparkle-Event", eventName);
                request.Headers.TryAddWithoutValidation("X-Sparkle-Signature", Sign(json, hook.Secret));
                var response = await clientHttp.SendAsync(request);
                status = (int)response.StatusCode;
                success = response.IsSuccessStatusCode;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Webhook {Event} failed for {Url}", eventName, hook.TargetUrl);
            }

            _db.WebhookDeliveries.Add(new EcomWebhookDelivery
            {
                ClientCode = client,
                Direction = "Out",
                EventName = eventName,
                TargetUrl = hook.TargetUrl,
                Payload = json,
                StatusCode = status,
                Success = success,
                CreatedOn = DateTime.UtcNow
            });
        }

        if (hooks.Count > 0)
            await _db.SaveChangesAsync();
    }

    public async Task<EcomWebhookDelivery> ReceiveAsync(string secret, string eventName, string payload)
    {
        var hook = await _db.WebhookSubscriptions.AsNoTracking()
            .FirstOrDefaultAsync(x => x.IsActive && x.Secret == secret);
        if (hook == null)
            return null;

        var row = new EcomWebhookDelivery
        {
            ClientCode = hook.ClientCode,
            Direction = "In",
            EventName = string.IsNullOrWhiteSpace(eventName) ? hook.EventName : eventName.Trim(),
            TargetUrl = hook.TargetUrl,
            Payload = payload,
            StatusCode = 202,
            Success = true,
            CreatedOn = DateTime.UtcNow
        };
        _db.WebhookDeliveries.Add(row);
        await _db.SaveChangesAsync();
        return row;
    }

    public static string Sign(string payload, string secret)
    {
        var key = Encoding.UTF8.GetBytes(secret ?? "");
        var hash = HMACSHA256.HashData(key, Encoding.UTF8.GetBytes(payload ?? ""));
        return "sha256=" + Convert.ToHexString(hash).ToLowerInvariant();
    }
}
