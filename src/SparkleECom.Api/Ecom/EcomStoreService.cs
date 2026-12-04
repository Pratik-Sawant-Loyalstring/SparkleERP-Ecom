using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using SparkleECom.Api.Integration;
using SparkleECom.Api.Webhooks;

namespace SparkleECom.Api.Ecom;

public class EcomStoreService
{
    private readonly EcomDbContext _ecom;
    private readonly OldErpClient _oldErp;
    private readonly WebhookService _webhooks;

    public EcomStoreService(EcomDbContext ecom, OldErpClient oldErp, WebhookService webhooks)
    {
        _ecom = ecom;
        _oldErp = oldErp;
        _webhooks = webhooks;
    }

    public Task<ErpCallResult> Categories(string clientCode, string authorization, CancellationToken cancellationToken)
        => _oldErp.SendAsync(HttpMethod.Post, "api/ProductMaster/GetAllCategory", Json(new { ClientCode = clientCode }), authorization, cancellationToken);

    public Task<ErpCallResult> Rates(string clientCode, string authorization, CancellationToken cancellationToken)
        => _oldErp.SendAsync(HttpMethod.Post, "api/ProductMaster/GetAllDailyRate", Json(new { ClientCode = clientCode }), authorization, cancellationToken);

    public Task<ErpCallResult> Products(string clientCode, string authorization, int page, int pageSize, string search, int? categoryId, CancellationToken cancellationToken)
        => _oldErp.SendAsync(HttpMethod.Post, "api/ProductMaster/GetAllLabeledStockByFilter", Json(new
        {
            ClientCode = clientCode,
            SearchQuery = search,
            CategoryId = categoryId ?? 0,
            PageNumber = page < 1 ? 1 : page,
            PageSize = pageSize < 1 ? 24 : Math.Min(pageSize, 100)
        }), authorization, cancellationToken);

    public Task<ErpCallResult> Product(string clientCode, string authorization, string itemCode, CancellationToken cancellationToken)
        => _oldErp.SendAsync(HttpMethod.Post, "api/ProductMaster/GetAllLabeledStockByFilter", Json(new
        {
            ClientCode = clientCode,
            ItemCode = itemCode,
            PageNumber = 1,
            PageSize = 20
        }), authorization, cancellationToken);

    public async Task<object> GetCart(string clientCode, string userName)
    {
        var cart = await OpenCart(clientCode, userName, create: false);
        if (cart == null)
            return new { Items = Array.Empty<EcomCartItem>(), SubTotal = 0m };
        return CartView(cart);
    }

    public async Task<object> AddCartItem(string clientCode, string userName, string authorization, EcomItemRequest request)
    {
        var stock = await FindStock(clientCode, authorization, request);
        var qty = request.Qty < 1 ? 1 : request.Qty;
        var cart = await OpenCart(clientCode, userName, create: true, request.CustomerId);
        var existing = cart.Items.FirstOrDefault(x => x.ItemCode == stock.ItemCode);
        if (existing == null)
        {
            cart.Items.Add(new EcomCartItem
            {
                ClientCode = Norm(clientCode),
                LabelledStockId = stock.LabelledStockId,
                SkuId = stock.SkuId,
                ItemCode = stock.ItemCode,
                ProductTitle = stock.ProductTitle,
                Qty = qty,
                UnitPrice = stock.Price,
                CreatedOn = DateTime.UtcNow
            });
        }
        else
        {
            existing.Qty += qty;
            existing.UnitPrice = stock.Price;
        }

        cart.LastUpdated = DateTime.UtcNow;
        await _ecom.SaveChangesAsync();
        var view = CartView(cart);
        await SafePublish(clientCode, "cart.item_added", view);
        return view;
    }

    public async Task<object> UpdateQty(string clientCode, string userName, int itemId, int qty)
    {
        var cart = await OpenCart(clientCode, userName, create: false);
        var item = cart?.Items.FirstOrDefault(x => x.Id == itemId);
        if (item == null)
            throw new InvalidOperationException("Cart item was not found.");
        if (qty < 1)
            _ecom.CartItems.Remove(item);
        else
            item.Qty = qty;
        cart.LastUpdated = DateTime.UtcNow;
        await _ecom.SaveChangesAsync();
        return CartView(cart);
    }

    public Task<object> RemoveCartItem(string clientCode, string userName, int itemId)
        => UpdateQty(clientCode, userName, itemId, 0);

    public async Task<List<EcomWishlist>> Wishlist(string clientCode, string userName)
    {
        var client = Norm(clientCode);
        return await _ecom.Wishlists.AsNoTracking()
            .Where(x => x.ClientCode == client && x.UserName == userName)
            .OrderByDescending(x => x.Id)
            .ToListAsync();
    }

    public async Task<List<EcomWishlist>> AddWishlist(string clientCode, string userName, string authorization, EcomItemRequest request)
    {
        var stock = await FindStock(clientCode, authorization, request);
        var client = Norm(clientCode);
        var exists = await _ecom.Wishlists.AnyAsync(x => x.ClientCode == client && x.UserName == userName && x.ItemCode == stock.ItemCode);
        if (!exists)
        {
            _ecom.Wishlists.Add(new EcomWishlist
            {
                ClientCode = client,
                UserName = userName,
                CustomerId = request.CustomerId,
                LabelledStockId = stock.LabelledStockId,
                SkuId = stock.SkuId,
                ItemCode = stock.ItemCode,
                ProductTitle = stock.ProductTitle,
                CreatedOn = DateTime.UtcNow
            });
            await _ecom.SaveChangesAsync();
        }
        return await Wishlist(clientCode, userName);
    }

    public async Task<List<EcomWishlist>> RemoveWishlist(string clientCode, string userName, int id)
    {
        var client = Norm(clientCode);
        var row = await _ecom.Wishlists.FirstOrDefaultAsync(x => x.Id == id && x.ClientCode == client && x.UserName == userName);
        if (row == null)
            throw new InvalidOperationException("Wishlist item was not found.");
        _ecom.Wishlists.Remove(row);
        await _ecom.SaveChangesAsync();
        return await Wishlist(clientCode, userName);
    }

    public async Task<EcomStoreOrder> Checkout(string clientCode, string userName, EcomCheckoutRequest request)
    {
        var cart = await OpenCart(clientCode, userName, create: false);
        if (cart == null || cart.Items.Count == 0)
            throw new InvalidOperationException("Cart is empty.");

        var now = DateTime.UtcNow;
        var order = new EcomStoreOrder
        {
            OrderNo = "EC" + now.ToString("yyyyMMddHHmmss"),
            ClientCode = Norm(clientCode),
            UserName = userName,
            CustomerId = request?.CustomerId ?? cart.CustomerId,
            Status = "Placed",
            Note = request?.Note,
            CreatedOn = now,
            SubTotal = cart.Items.Sum(x => x.UnitPrice * x.Qty),
            Items = cart.Items.Select(x => new EcomStoreOrderItem
            {
                ClientCode = x.ClientCode,
                LabelledStockId = x.LabelledStockId,
                SkuId = x.SkuId,
                ItemCode = x.ItemCode,
                ProductTitle = x.ProductTitle,
                Qty = x.Qty,
                UnitPrice = x.UnitPrice
            }).ToList()
        };
        _ecom.StoreOrders.Add(order);
        cart.Status = "CheckedOut";
        cart.LastUpdated = now;
        await _ecom.SaveChangesAsync();
        order.OrderNo = "EC" + order.Id.ToString("D6");
        await _ecom.SaveChangesAsync();
        await SafePublish(clientCode, "order.placed", order);
        return order;
    }

    public async Task<ErpCallResult> PushOrder(string clientCode, string userName, string authorization, int id, string path, CancellationToken cancellationToken)
    {
        var client = Norm(clientCode);
        var order = await _ecom.StoreOrders.AsNoTracking().Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id && x.ClientCode == client && x.UserName == userName, cancellationToken);
        if (order == null)
            throw new InvalidOperationException("Order was not found.");

        var result = await _oldErp.SendAsync(HttpMethod.Post, string.IsNullOrWhiteSpace(path) ? "api/Order/AddCustomOrder" : path, Json(order), authorization, cancellationToken);
        await SafePublish(clientCode, "order.pushed", new { order.OrderNo, result.StatusCode });
        return result;
    }

    public Task<List<EcomStoreOrder>> Orders(string clientCode, string userName)
    {
        var client = Norm(clientCode);
        return _ecom.StoreOrders.AsNoTracking().Include(x => x.Items)
            .Where(x => x.ClientCode == client && x.UserName == userName)
            .OrderByDescending(x => x.Id)
            .ToListAsync();
    }

    public async Task<EcomStoreOrder> Order(string clientCode, string userName, int id)
    {
        var client = Norm(clientCode);
        var row = await _ecom.StoreOrders.AsNoTracking().Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.Id == id && x.ClientCode == client && x.UserName == userName);
        if (row == null)
            throw new InvalidOperationException("Order was not found.");
        return row;
    }

    public Task<List<EcomBanner>> Banners(string clientCode, bool activeOnly)
    {
        var client = Norm(clientCode);
        var query = _ecom.Banners.AsNoTracking().Where(x => x.ClientCode == client);
        if (activeOnly)
            query = query.Where(x => x.IsActive);
        return query.OrderBy(x => x.SortOrder).ThenByDescending(x => x.Id).ToListAsync();
    }

    public async Task<EcomBanner> SaveBanner(string clientCode, int? id, EcomBannerRequest request)
    {
        if (string.IsNullOrWhiteSpace(request?.Title))
            throw new InvalidOperationException("Title is required.");
        var client = Norm(clientCode);
        EcomBanner row;
        if (id.HasValue)
        {
            row = await _ecom.Banners.FirstOrDefaultAsync(x => x.Id == id.Value && x.ClientCode == client);
            if (row == null)
                throw new InvalidOperationException("Banner was not found.");
        }
        else
        {
            row = new EcomBanner { ClientCode = client, CreatedOn = DateTime.UtcNow };
            _ecom.Banners.Add(row);
        }
        row.Title = request.Title.Trim();
        row.ImageUrl = request.ImageUrl;
        row.LinkUrl = request.LinkUrl;
        row.SortOrder = request.SortOrder;
        row.IsActive = request.IsActive;
        row.LastUpdated = DateTime.UtcNow;
        await _ecom.SaveChangesAsync();
        return row;
    }

    public async Task DeleteBanner(string clientCode, int id)
    {
        var client = Norm(clientCode);
        var row = await _ecom.Banners.FirstOrDefaultAsync(x => x.Id == id && x.ClientCode == client);
        if (row == null)
            throw new InvalidOperationException("Banner was not found.");
        _ecom.Banners.Remove(row);
        await _ecom.SaveChangesAsync();
    }

    public Task<List<EcomProductPublish>> Publications(string clientCode)
    {
        var client = Norm(clientCode);
        return _ecom.ProductPublishes.AsNoTracking()
            .Where(x => x.ClientCode == client)
            .OrderBy(x => x.SortOrder)
            .ThenByDescending(x => x.Id)
            .ToListAsync();
    }

    public async Task<EcomProductPublish> Publish(string clientCode, string authorization, EcomPublishRequest request)
    {
        var stock = await FindStock(clientCode, authorization, new EcomItemRequest
        {
            ItemCode = request.ItemCode,
            LabelledStockId = request.LabelledStockId
        });
        var client = Norm(clientCode);
        var row = await _ecom.ProductPublishes.FirstOrDefaultAsync(x => x.ClientCode == client && x.ItemCode == stock.ItemCode);
        if (row == null)
        {
            row = new EcomProductPublish { ClientCode = client, CreatedOn = DateTime.UtcNow };
            _ecom.ProductPublishes.Add(row);
        }
        row.LabelledStockId = stock.LabelledStockId;
        row.SkuId = stock.SkuId;
        row.ItemCode = stock.ItemCode;
        row.IsPublished = request.IsPublished;
        row.WebsiteTitle = string.IsNullOrWhiteSpace(request.WebsiteTitle) ? stock.ProductTitle : request.WebsiteTitle.Trim();
        row.WebsitePrice = request.WebsitePrice;
        row.SortOrder = request.SortOrder;
        row.LastUpdated = DateTime.UtcNow;
        await _ecom.SaveChangesAsync();
        await SafePublish(clientCode, "product.published", row);
        return row;
    }

    private async Task<EcomCart> OpenCart(string clientCode, string userName, bool create, int? customerId = null)
    {
        var client = Norm(clientCode);
        var cart = await _ecom.Carts.Include(x => x.Items)
            .FirstOrDefaultAsync(x => x.ClientCode == client && x.UserName == userName && x.Status == "Open");
        if (cart == null && create)
        {
            cart = new EcomCart
            {
                ClientCode = client,
                UserName = userName,
                CustomerId = customerId,
                Status = "Open",
                CreatedOn = DateTime.UtcNow,
                LastUpdated = DateTime.UtcNow
            };
            _ecom.Carts.Add(cart);
            await _ecom.SaveChangesAsync();
        }
        else if (cart != null && customerId.HasValue)
        {
            cart.CustomerId = customerId;
        }
        return cart;
    }

    private async Task<StockCard> FindStock(string clientCode, string authorization, EcomItemRequest request)
    {
        if (request == null || (string.IsNullOrWhiteSpace(request.ItemCode) && !request.LabelledStockId.HasValue))
            throw new InvalidOperationException("ItemCode is required.");

        var result = await _oldErp.SendAsync(HttpMethod.Post, "api/ProductMaster/GetAllLabeledStockByFilter", Json(new
        {
            ClientCode = clientCode,
            ItemCode = request.ItemCode,
            PageNumber = 1,
            PageSize = 20
        }), authorization, CancellationToken.None);

        if (result.StatusCode == 401)
            throw new UnauthorizedAccessException("The old ERP API rejected this login token.");
        if (result.StatusCode >= 400)
            throw new InvalidOperationException("The old ERP API could not load this item.");

        var stock = StockJson.Find(result.Body, request.LabelledStockId, request.ItemCode);
        if (stock == null)
            throw new InvalidOperationException("That item was not found in the old ERP API for this client.");
        return stock;
    }

    private async Task SafePublish(string clientCode, string eventName, object payload)
    {
        try
        {
            await _webhooks.PublishAsync(clientCode, eventName, payload);
        }
        catch
        {
            // A webhook failure must not roll back the store action.
        }
    }

    private static object CartView(EcomCart cart) => new
    {
        cart.Id,
        cart.ClientCode,
        cart.UserName,
        cart.CustomerId,
        cart.Status,
        SubTotal = cart.Items.Sum(x => x.UnitPrice * x.Qty),
        cart.Items
    };

    private static string Json(object value) => JsonSerializer.Serialize(value, new JsonSerializerOptions { PropertyNamingPolicy = null });
    private static string Norm(string value) => (value ?? "").Trim().ToUpperInvariant();
}

internal static class StockJson
{
    public static StockCard Find(string json, int? labelledStockId, string itemCode)
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;
        using var document = JsonDocument.Parse(json);
        StockCard match = null;
        Walk(document.RootElement, labelledStockId, itemCode, ref match);
        return match;
    }

    private static void Walk(JsonElement element, int? labelledStockId, string itemCode, ref StockCard match)
    {
        if (match != null)
            return;
        if (element.ValueKind == JsonValueKind.Object && LooksLikeStock(element))
        {
            var code = ReadString(element, "ItemCode");
            var id = ReadInt(element, "Id") ?? ReadInt(element, "LabelledStockId");
            var codeOk = string.IsNullOrWhiteSpace(itemCode) || string.Equals(code, itemCode, StringComparison.OrdinalIgnoreCase);
            var idOk = !labelledStockId.HasValue || id == labelledStockId;
            if (codeOk && idOk && !string.IsNullOrWhiteSpace(code))
            {
                match = new StockCard
                {
                    LabelledStockId = id ?? 0,
                    SkuId = ReadInt(element, "SKUId") ?? 0,
                    ItemCode = code,
                    ProductTitle = ReadString(element, "ProductTitle") ?? ReadString(element, "Description") ?? code,
                    Price = ReadDecimal(element, "OfferPrice") ?? ReadDecimal(element, "MRP") ?? ReadDecimal(element, "WebsitePrice") ?? 0m
                };
                return;
            }
        }

        if (element.ValueKind == JsonValueKind.Object)
        {
            foreach (var property in element.EnumerateObject())
                Walk(property.Value, labelledStockId, itemCode, ref match);
        }
        else if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
                Walk(item, labelledStockId, itemCode, ref match);
        }
    }

    private static bool LooksLikeStock(JsonElement element)
        => element.TryGetProperty("ItemCode", out _) || element.TryGetProperty("itemCode", out _);

    private static string ReadString(JsonElement element, string name)
    {
        if (!TryProperty(element, name, out var value))
            return null;
        return value.ValueKind == JsonValueKind.String ? value.GetString() : value.ToString();
    }

    private static int? ReadInt(JsonElement element, string name)
    {
        if (!TryProperty(element, name, out var value))
            return null;
        if (value.ValueKind == JsonValueKind.Number && value.TryGetInt32(out var number))
            return number;
        if (value.ValueKind == JsonValueKind.String && int.TryParse(value.GetString(), out number))
            return number;
        return null;
    }

    private static decimal? ReadDecimal(JsonElement element, string name)
    {
        var text = ReadString(element, name);
        if (string.IsNullOrWhiteSpace(text))
            return null;
        if (decimal.TryParse(text, System.Globalization.NumberStyles.Any, System.Globalization.CultureInfo.InvariantCulture, out var amount))
            return amount;
        if (decimal.TryParse(text, out amount))
            return amount;
        return null;
    }

    private static bool TryProperty(JsonElement element, string name, out JsonElement value)
    {
        if (element.TryGetProperty(name, out value))
            return true;
        foreach (var property in element.EnumerateObject())
        {
            if (string.Equals(property.Name, name, StringComparison.OrdinalIgnoreCase))
            {
                value = property.Value;
                return true;
            }
        }
        value = default;
        return false;
    }
}

internal sealed class StockCard
{
    public int LabelledStockId { get; set; }
    public int SkuId { get; set; }
    public string ItemCode { get; set; }
    public string ProductTitle { get; set; }
    public decimal Price { get; set; }
}
