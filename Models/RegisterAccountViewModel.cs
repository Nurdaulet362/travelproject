using System.ComponentModel.DataAnnotations;

namespace TravelProject.Models;

public class RegisterAccountViewModel
{
    [Required(ErrorMessage = "Аты-жөніңізді енгізіңіз.")]
    [StringLength(80, ErrorMessage = "Аты-жөні 80 таңбадан аспауы керек.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email енгізіңіз.")]
    [EmailAddress(ErrorMessage = "Email форматы дұрыс емес.")]
    public string Email { get; set; } = string.Empty;

    [Required(ErrorMessage = "Телефон нөмірін енгізіңіз.")]
    [Phone(ErrorMessage = "Телефон форматы дұрыс емес.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөз енгізіңіз.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Құпиясөз 6-100 таңба аралығында болуы керек.")]
    [DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    [Required(ErrorMessage = "Құпиясөзді қайталап енгізіңіз.")]
    [DataType(DataType.Password)]
    [Compare(nameof(Password), ErrorMessage = "Құпиясөздер бірдей емес.")]
    public string ConfirmPassword { get; set; } = string.Empty;
}
