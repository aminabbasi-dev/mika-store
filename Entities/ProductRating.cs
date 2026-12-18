namespace MikaStore.Entities;

public class ProductRating : BaseEntity, IAuditable
{
    public int ProductId { get; set; }
    public Product Product { get; set; } = default!;

    public int UserId { get; set; }
    public User User { get; set; } = default!;

    public byte Score { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}
