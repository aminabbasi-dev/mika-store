using MikaStore.Enums;

namespace MikaStore.Entities;

public class Order : BaseEntity, IAuditable
{
    public string OrderNumber { get; set; } = default!;
    public OrderStatus Status { get; set; } = OrderStatus.Pending;

    public int UserId { get; set; }
    public User User { get; set; } = default!;

    public int? CouponId { get; set; }
    public Coupon? Coupon { get; set; }

    public required string FullAddress { get; set; } = string.Empty;
    public string PostalCode { get; set; } = default!;

    public decimal CouponDiscount { get; set; }
    public decimal TotalPrice { get; set; }

    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
