using System.ComponentModel.DataAnnotations;

namespace TravelProject.Models;

public class UserAccount
{
    public int Id { get; set; }

    [Required]
    [StringLength(80)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    [EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    [StringLength(25)]
    public string Phone { get; set; } = string.Empty;

    public ICollection<TravelHistoryEntry> TravelHistoryEntries { get; set; } = new List<TravelHistoryEntry>();
    public ICollection<TourOffer> TourOffers { get; set; } = new List<TourOffer>();
}
