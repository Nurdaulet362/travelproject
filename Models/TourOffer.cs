using System.ComponentModel.DataAnnotations;

namespace TravelProject.Models;

public class TourOffer
{
    public int Id { get; set; }

    public int OwnerAccountId { get; set; }
    public UserAccount OwnerAccount { get; set; } = null!;

    [Required]
    [StringLength(160)]
    public string Title { get; set; } = string.Empty;

    [StringLength(120)]
    public string Country { get; set; } = "Kazakhstan";

    [Required]
    [StringLength(120)]
    public string FromCity { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string ToCity { get; set; } = string.Empty;

    [Required]
    [StringLength(24)]
    public string TransportType { get; set; } = "rail";

    [Range(0, 99999999)]
    public decimal Price { get; set; }

    [Range(1, 720)]
    public int DurationHours { get; set; }

    [StringLength(1200)]
    public string Description { get; set; } = string.Empty;

    [StringLength(500)]
    public string BookingUrl { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
