using MikaStore.Enums;

namespace MikaStore.Entities;

public class Coupon : BaseEntity, IAuditable
{
    public string Code { get; set; } = default!;

    public decimal Value { get; set; }

    public DateTime? ExpiresAt { get; set; }
    public int? UsageLimit { get; set; }
    public int UsedCount { get; set; }
    public bool IsActive { get; set; } = true;

    public ICollection<Order> Orders { get; set; } = new List<Order>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
