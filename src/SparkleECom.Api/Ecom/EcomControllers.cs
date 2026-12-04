using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SparkleECom.Api.Integration;
using SparkleECom.Api.Webhooks;

namespace SparkleECom.Api.Ecom;

[ApiController]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class EcomAuthController : ControllerBase
{
    [HttpGet("api/ecom/auth/me")]
    public IActionResult Me()
    {
        return Ok(new
        {
            Success = true,
            Message = "Login token accepted.",
            Data = new
            {
                UserName = EcomPrincipal.UserName(User),
                ClientCode = EcomPrincipal.ClientCode(User)
            }
        });
    }
}

[ApiController]
[Route("api/ecom/catalog")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class EcomCatalogController : ControllerBase
{
    private readonly EcomStoreService _store;
    public EcomCatalogController(EcomStoreService store) => _store = store;

    [HttpGet("categories")]
    public Task<IActionResult> Categories(CancellationToken cancellationToken)
        => Forward(_store.Categories(Client(), Token(), cancellationToken));

    [HttpGet("rates")]
    public Task<IActionResult> Rates(CancellationToken cancellationToken)
        => Forward(_store.Rates(Client(), Token(), cancellationToken));

    [HttpGet("products")]
    public Task<IActionResult> Products([FromQuery] int page = 1, [FromQuery] int pageSize = 24, [FromQuery] string search = null, [FromQuery] int? categoryId = null, CancellationToken cancellationToken = default)
        => Forward(_store.Products(Client(), Token(), page, pageSize, search, categoryId, cancellationToken));

    [HttpGet("products/{itemCode}")]
    public Task<IActionResult> Product(string itemCode, CancellationToken cancellationToken)
        => Forward(_store.Product(Client(), Token(), itemCode, cancellationToken));

    private string Client() => EcomPrincipal.RequireClient(User);
    private string Token() => EcomPrincipal.Authorization(Request);
    private static async Task<IActionResult> Forward(Task<ErpCallResult> call)
    {
        var result = await call;
        return new ContentResult { StatusCode = result.StatusCode, Content = result.Body, ContentType = "application/json" };
    }
}

[ApiController]
[Route("api/erp/{controller}/{action}")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class ErpGatewayController : ControllerBase
{
    private readonly OldErpClient _oldErp;
    public ErpGatewayController(OldErpClient oldErp) => _oldErp = oldErp;

    [HttpPost]
    [HttpPut]
    [HttpPatch]
    [HttpDelete]
    [HttpGet]
    public async Task<IActionResult> Forward(string controller, string action, CancellationToken cancellationToken)
    {
        var body = "";
        if (Request.ContentLength.GetValueOrDefault() > 0)
        {
            using var reader = new StreamReader(Request.Body);
            body = await reader.ReadToEndAsync(cancellationToken);
        }

        var result = await _oldErp.SendAsync(new HttpMethod(Request.Method), $"api/{controller}/{action}", body, EcomPrincipal.Authorization(Request), cancellationToken);
        return new ContentResult { StatusCode = result.StatusCode, Content = result.Body, ContentType = "application/json" };
    }
}

[ApiController]
[Route("api/ecom/cart")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class EcomCartController : ControllerBase
{
    private readonly EcomStoreService _store;
    public EcomCartController(EcomStoreService store) => _store = store;

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _store.GetCart(Client(), UserName()));

    [HttpPost("items")]
    public async Task<IActionResult> Add([FromBody] EcomItemRequest request)
        => Ok(await _store.AddCartItem(Client(), UserName(), Token(), request));

    [HttpPut("items/{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] EcomQtyRequest request)
        => Ok(await _store.UpdateQty(Client(), UserName(), id, request.Qty));

    [HttpDelete("items/{id:int}")]
    public async Task<IActionResult> Remove(int id)
        => Ok(await _store.RemoveCartItem(Client(), UserName(), id));

    private string Client() => EcomPrincipal.RequireClient(User);
    private string UserName() => EcomPrincipal.UserName(User);
    private string Token() => EcomPrincipal.Authorization(Request);
}

[ApiController]
[Route("api/ecom/wishlist")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class EcomWishlistController : ControllerBase
{
    private readonly EcomStoreService _store;
    public EcomWishlistController(EcomStoreService store) => _store = store;

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _store.Wishlist(Client(), UserName()));

    [HttpPost("items")]
    public async Task<IActionResult> Add([FromBody] EcomItemRequest request)
        => Ok(await _store.AddWishlist(Client(), UserName(), Token(), request));

    [HttpDelete("items/{id:int}")]
    public async Task<IActionResult> Remove(int id)
        => Ok(await _store.RemoveWishlist(Client(), UserName(), id));

    private string Client() => EcomPrincipal.RequireClient(User);
    private string UserName() => EcomPrincipal.UserName(User);
    private string Token() => EcomPrincipal.Authorization(Request);
}

[ApiController]
[Route("api/ecom/orders")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class EcomOrderController : ControllerBase
{
    private readonly EcomStoreService _store;
    public EcomOrderController(EcomStoreService store) => _store = store;

    [HttpGet]
    public async Task<IActionResult> List() => Ok(await _store.Orders(Client(), UserName()));

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id) => Ok(await _store.Order(Client(), UserName(), id));

    [HttpPost("checkout")]
    public async Task<IActionResult> Checkout([FromBody] EcomCheckoutRequest request)
        => Ok(await _store.Checkout(Client(), UserName(), request));

    [HttpPost("{id:int}/push")]
    public async Task<IActionResult> Push(int id, [FromBody] PushOrderRequest request, CancellationToken cancellationToken)
    {
        var result = await _store.PushOrder(Client(), UserName(), Token(), id, request?.Path, cancellationToken);
        return new ContentResult { StatusCode = result.StatusCode, Content = result.Body, ContentType = "application/json" };
    }

    private string Client() => EcomPrincipal.RequireClient(User);
    private string UserName() => EcomPrincipal.UserName(User);
    private string Token() => EcomPrincipal.Authorization(Request);
}

[ApiController]
[Route("api/ecom/banners")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class EcomBannerController : ControllerBase
{
    private readonly EcomStoreService _store;
    public EcomBannerController(EcomStoreService store) => _store = store;

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] bool activeOnly = false) => Ok(await _store.Banners(Client(), activeOnly));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] EcomBannerRequest request) => Ok(await _store.SaveBanner(Client(), null, request));

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] EcomBannerRequest request) => Ok(await _store.SaveBanner(Client(), id, request));

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await _store.DeleteBanner(Client(), id);
        return Ok(new { Success = true });
    }

    private string Client() => EcomPrincipal.RequireClient(User);
}

[ApiController]
[Route("api/ecom/publish")]
[Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
public class EcomPublishController : ControllerBase
{
    private readonly EcomStoreService _store;
    public EcomPublishController(EcomStoreService store) => _store = store;

    [HttpGet]
    public async Task<IActionResult> List() => Ok(await _store.Publications(Client()));

    [HttpPost]
    public async Task<IActionResult> Save([FromBody] EcomPublishRequest request)
        => Ok(await _store.Publish(Client(), Token(), request));

    private string Client() => EcomPrincipal.RequireClient(User);
    private string Token() => EcomPrincipal.Authorization(Request);
}

[ApiController]
[Route("api/webhooks")]
public class WebhookController : ControllerBase
{
    private readonly EcomDbContext _db;
    private readonly WebhookService _webhooks;

    public WebhookController(EcomDbContext db, WebhookService webhooks)
    {
        _db = db;
        _webhooks = webhooks;
    }

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpGet("subscriptions")]
    public async Task<IActionResult> List()
    {
        var client = EcomPrincipal.RequireClient(User);
        var rows = await _db.WebhookSubscriptions.AsNoTracking()
            .Where(x => x.ClientCode == client.Trim().ToUpperInvariant())
            .OrderByDescending(x => x.Id)
            .ToListAsync();
        return Ok(rows);
    }

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpPost("subscriptions")]
    public async Task<IActionResult> Create([FromBody] WebhookSubscriptionRequest request)
    {
        if (string.IsNullOrWhiteSpace(request?.TargetUrl) || string.IsNullOrWhiteSpace(request.EventName))
            return BadRequest(new { Success = false, Message = "EventName and TargetUrl are required." });
        if (!Uri.TryCreate(request.TargetUrl, UriKind.Absolute, out var uri) || (uri.Scheme != "https" && uri.Scheme != "http"))
            return BadRequest(new { Success = false, Message = "TargetUrl must be an http or https URL." });

        var row = new EcomWebhookSubscription
        {
            ClientCode = EcomPrincipal.RequireClient(User).Trim().ToUpperInvariant(),
            EventName = request.EventName.Trim(),
            TargetUrl = request.TargetUrl.Trim(),
            Secret = string.IsNullOrWhiteSpace(request.Secret) ? Guid.NewGuid().ToString("N") : request.Secret.Trim(),
            IsActive = request.IsActive,
            CreatedOn = DateTime.UtcNow
        };
        _db.WebhookSubscriptions.Add(row);
        await _db.SaveChangesAsync();
        return Ok(row);
    }

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpDelete("subscriptions/{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var client = EcomPrincipal.RequireClient(User).Trim().ToUpperInvariant();
        var row = await _db.WebhookSubscriptions.FirstOrDefaultAsync(x => x.Id == id && x.ClientCode == client);
        if (row == null)
            return NotFound();
        _db.WebhookSubscriptions.Remove(row);
        await _db.SaveChangesAsync();
        return Ok(new { Success = true });
    }

    [Authorize(AuthenticationSchemes = JwtBearerDefaults.AuthenticationScheme)]
    [HttpGet("deliveries")]
    public async Task<IActionResult> Deliveries()
    {
        var client = EcomPrincipal.RequireClient(User).Trim().ToUpperInvariant();
        var rows = await _db.WebhookDeliveries.AsNoTracking()
            .Where(x => x.ClientCode == client)
            .OrderByDescending(x => x.Id)
            .Take(100)
            .ToListAsync();
        return Ok(rows);
    }

    [HttpPost("inbound")]
    public async Task<IActionResult> Inbound()
    {
        if (!Request.Headers.TryGetValue("X-Webhook-Secret", out var secret) || string.IsNullOrWhiteSpace(secret))
            return Unauthorized(new { Success = false, Message = "X-Webhook-Secret is required." });
        Request.Headers.TryGetValue("X-Sparkle-Event", out var eventName);
        using var reader = new StreamReader(Request.Body);
        var payload = await reader.ReadToEndAsync();
        var row = await _webhooks.ReceiveAsync(secret.ToString(), eventName.ToString(), payload);
        if (row == null)
            return Unauthorized(new { Success = false, Message = "Webhook secret was not recognized." });
        return Accepted(row);
    }
}

[ApiController]
[Route("api/ecom/health")]
public class EcomHealthController : ControllerBase
{
    private readonly IConfiguration _configuration;

    public EcomHealthController(IConfiguration configuration) => _configuration = configuration;

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var names = new List<string>();
        await using var connection = new Microsoft.Data.SqlClient.SqlConnection(_configuration.GetConnectionString("Database"));
        await connection.OpenAsync();
        await using var command = new Microsoft.Data.SqlClient.SqlCommand(
            "SELECT name FROM sys.tables WHERE name LIKE 'tblEcom%' ORDER BY name", connection);
        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
            names.Add(reader.GetString(0));

        return Ok(new
        {
            Success = true,
            Message = "E-com tables only. ERP data is loaded by calling the old API.",
            OldErp = _configuration["OldErp:BaseUrl"],
            Tables = names
        });
    }
}

internal static class EcomPrincipal
{
    public static string ClientCode(ClaimsPrincipal user)
        => user.FindFirst("ClientCode")?.Value ?? "";

    public static string UserName(ClaimsPrincipal user)
        => user.FindFirst(ClaimTypes.NameIdentifier)?.Value
           ?? user.FindFirst(JwtRegisteredClaimNames.Sub)?.Value
           ?? user.Identity?.Name
           ?? "";

    public static string RequireClient(ClaimsPrincipal user)
    {
        var client = ClientCode(user);
        if (string.IsNullOrWhiteSpace(client))
            throw new UnauthorizedAccessException("Token has no ClientCode claim.");
        return client;
    }

    public static string Authorization(HttpRequest request)
    {
        if (!request.Headers.TryGetValue("Authorization", out var value) || string.IsNullOrWhiteSpace(value))
            throw new UnauthorizedAccessException("Authorization header is required.");
        return value.ToString();
    }
}
