using System.ComponentModel.DataAnnotations;

namespace TravelProject.Models;

public class RegistrationFormModel
{
    [Required(ErrorMessage = "Аты-жөніңізді енгізіңіз.")]
    [StringLength(80, ErrorMessage = "Аты-жөні 80 таңбадан аспауы керек.")]
    public string FullName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Телефон нөмірін енгізіңіз.")]
    [Phone(ErrorMessage = "Телефон форматы дұрыс емес.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "Сапар бағытын таңдаңыз.")]
    [StringLength(100, ErrorMessage = "Бағыт атауы 100 таңбадан аспауы керек.")]
    public string Destination { get; set; } = string.Empty;
}
