namespace MikaStore.Entities;

public class Cart : BaseEntity, IAuditable
{
    public int UserId { get; set; }
    public User User { get; set; } = default!;

    public ICollection<CartItem> Items { get; set; } = new List<CartItem>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

}
