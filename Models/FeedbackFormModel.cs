using System.ComponentModel.DataAnnotations;

namespace TravelProject.Models;

public class FeedbackFormModel
{
    [Required(ErrorMessage = "Аты-жөніңізді енгізіңіз.")]
    [StringLength(80, ErrorMessage = "Аты-жөні 80 таңбадан аспауы керек.")]
    public string Name { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email енгізіңіз.")]
    [EmailAddress(ErrorMessage = "Email форматы дұрыс емес.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Хабарлама жазыңыз.")]
    [StringLength(600, MinimumLength = 10, ErrorMessage = "Хабарлама 10-600 таңба аралығында болуы керек.")]
    public string Message { get; set; } = string.Empty;
}
