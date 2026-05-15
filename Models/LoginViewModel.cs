using System.ComponentModel.DataAnnotations;

namespace TravelProject.Models;

public class LoginViewModel
{
    [Required(ErrorMessage = "Email енгізіңіз.")]
    [EmailAddress(ErrorMessage = "Email форматы дұрыс емес.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөз енгізіңіз.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;
}
