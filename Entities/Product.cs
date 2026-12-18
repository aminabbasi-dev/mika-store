using System.ComponentModel.DataAnnotations.Schema;

namespace MikaStore.Entities;

public class Product : BaseEntity, IAuditable, ISoftDeletable
{
    public required string Title { get; set; } = default!;
    public required string Description { get; set; } = string.Empty;
    public required string ImageUrl { get; set; } = string.Empty;

    public decimal Price { get; set; }
    public byte DiscountPercent { get; set; }

    public double AverageRating { get; set; }
    public int RatingCount { get; set; }

    public int CategoryId { get; set; }
    public Category Category { get; set; } = default!;

    public ICollection<ProductRating> Ratings { get; set; } = new List<ProductRating>();

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime? DeletedAt { get; set; }

}
