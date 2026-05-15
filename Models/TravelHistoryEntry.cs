using System.ComponentModel.DataAnnotations;

namespace TravelProject.Models;

public class TravelHistoryEntry
{
    public int Id { get; set; }

    public int UserAccountId { get; set; }
    public UserAccount UserAccount { get; set; } = null!;

    [Required]
    [StringLength(140)]
    public string PlaceName { get; set; } = string.Empty;

    [StringLength(120)]
    public string Country { get; set; } = "Kazakhstan";

    [StringLength(120)]
    public string City { get; set; } = string.Empty;

    [StringLength(24)]
    public string TransportType { get; set; } = "car";

    [StringLength(24)]
    public string RouteMode { get; set; } = "direct";

    public decimal? Budget { get; set; }
    public int? DurationHours { get; set; }

    public double? StartLatitude { get; set; }
    public double? StartLongitude { get; set; }

    public DateTimeOffset VisitedAt { get; set; } = DateTimeOffset.UtcNow;

    [StringLength(1200)]
    public string Notes { get; set; } = string.Empty;

    public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow;
}
