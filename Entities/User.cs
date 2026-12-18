using MikaStore.Enums;

namespace MikaStore.Entities;

public class User : BaseEntity, IAuditable
{
    public string FullName { get; set; } = default!;
    public string PasswordHash { get; set; } = default!;
    public required string PhoneNumber { get; set; } = string.Empty;
    public UserRole Role { get; set; } = UserRole.Customer;
    public string FullAddress { get; set; } = string.Empty;


    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public Cart? Cart { get; set; }
    public ICollection<Order> Orders { get; set; } = new List<Order>();
    public ICollection<ProductRating> Ratings { get; set; } = new List<ProductRating>();
}
