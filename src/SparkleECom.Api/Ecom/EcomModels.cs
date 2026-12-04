using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SparkleECom.Api.Ecom;

[Table("tblEcomCart")]
public class EcomCart
{
    [Key]
    public int Id { get; set; }
    public string ClientCode { get; set; }
    public string UserName { get; set; }
    public int? CustomerId { get; set; }
    public string Status { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime LastUpdated { get; set; }
    public List<EcomCartItem> Items { get; set; } = new();
}

[Table("tblEcomCartItem")]
public class EcomCartItem
{
    [Key]
    public int Id { get; set; }
    public int CartId { get; set; }
    public string ClientCode { get; set; }
    public int? LabelledStockId { get; set; }
    public int? SkuId { get; set; }
    public string ItemCode { get; set; }
    public string ProductTitle { get; set; }
    public int Qty { get; set; }
    public decimal UnitPrice { get; set; }
    public DateTime CreatedOn { get; set; }
}

[Table("tblEcomWishlist")]
public class EcomWishlist
{
    [Key]
    public int Id { get; set; }
    public string ClientCode { get; set; }
    public string UserName { get; set; }
    public int? CustomerId { get; set; }
    public int? LabelledStockId { get; set; }
    public int? SkuId { get; set; }
    public string ItemCode { get; set; }
    public string ProductTitle { get; set; }
    public DateTime CreatedOn { get; set; }
}

[Table("tblEcomStoreOrder")]
public class EcomStoreOrder
{
    [Key]
    public int Id { get; set; }
    public string OrderNo { get; set; }
    public string ClientCode { get; set; }
    public string UserName { get; set; }
    public int? CustomerId { get; set; }
    public string Status { get; set; }
    public decimal SubTotal { get; set; }
    public string Note { get; set; }
    public DateTime CreatedOn { get; set; }
    public List<EcomStoreOrderItem> Items { get; set; } = new();
}

[Table("tblEcomStoreOrderItem")]
public class EcomStoreOrderItem
{
    [Key]
    public int Id { get; set; }
    public int OrderId { get; set; }
    public string ClientCode { get; set; }
    public int? LabelledStockId { get; set; }
    public int? SkuId { get; set; }
    public string ItemCode { get; set; }
    public string ProductTitle { get; set; }
    public int Qty { get; set; }
    public decimal UnitPrice { get; set; }
}

[Table("tblEcomBanner")]
public class EcomBanner
{
    [Key]
    public int Id { get; set; }
    public string ClientCode { get; set; }
    public string Title { get; set; }
    public string ImageUrl { get; set; }
    public string LinkUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime LastUpdated { get; set; }
}

[Table("tblEcomProductPublish")]
public class EcomProductPublish
{
    [Key]
    public int Id { get; set; }
    public string ClientCode { get; set; }
    public int? LabelledStockId { get; set; }
    public int? SkuId { get; set; }
    public string ItemCode { get; set; }
    public bool IsPublished { get; set; }
    public string WebsiteTitle { get; set; }
    public decimal? WebsitePrice { get; set; }
    public int SortOrder { get; set; }
    public DateTime CreatedOn { get; set; }
    public DateTime LastUpdated { get; set; }
}

public class EcomItemRequest
{
    public int? LabelledStockId { get; set; }
    public string ItemCode { get; set; }
    public int Qty { get; set; } = 1;
    public int? CustomerId { get; set; }
}

public class EcomQtyRequest
{
    public int Qty { get; set; }
}

public class EcomCheckoutRequest
{
    public int? CustomerId { get; set; }
    public string Note { get; set; }
}

public class EcomBannerRequest
{
    public string Title { get; set; }
    public string ImageUrl { get; set; }
    public string LinkUrl { get; set; }
    public int SortOrder { get; set; }
    public bool IsActive { get; set; } = true;
}

public class EcomPublishRequest
{
    public int? LabelledStockId { get; set; }
    public string ItemCode { get; set; }
    public bool IsPublished { get; set; } = true;
    public string WebsiteTitle { get; set; }
    public decimal? WebsitePrice { get; set; }
    public int SortOrder { get; set; }
}

[Table("tblEcomWebhookSubscription")]
public class EcomWebhookSubscription
{
    [Key]
    public int Id { get; set; }
    public string ClientCode { get; set; }
    public string EventName { get; set; }
    public string TargetUrl { get; set; }
    public string Secret { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedOn { get; set; }
}

[Table("tblEcomWebhookDelivery")]
public class EcomWebhookDelivery
{
    [Key]
    public int Id { get; set; }
    public string ClientCode { get; set; }
    public string Direction { get; set; }
    public string EventName { get; set; }
    public string TargetUrl { get; set; }
    public string Payload { get; set; }
    public int? StatusCode { get; set; }
    public bool Success { get; set; }
    public DateTime CreatedOn { get; set; }
}

public class WebhookSubscriptionRequest
{
    public string EventName { get; set; }
    public string TargetUrl { get; set; }
    public string Secret { get; set; }
    public bool IsActive { get; set; } = true;
}

public class PushOrderRequest
{
    public string Path { get; set; } = "api/Order/AddCustomOrder";
}
