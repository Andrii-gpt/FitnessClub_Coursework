using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Mvc.Models;

public class Member
{
    public int Id { get; set; }

    [Display(Name = "ПІБ")]
    [Required(ErrorMessage = "Вкажіть ПІБ клієнта")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "ПІБ має містити від 3 до 100 символів")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Вкажіть email")]
    [EmailAddress(ErrorMessage = "Невірний формат email")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Телефон")]
    [Required(ErrorMessage = "Вкажіть телефон")]
    [RegularExpression(@"^\+380\d{9}$", ErrorMessage = "Телефон у форматі +380XXXXXXXXX")]
    public string Phone { get; set; } = string.Empty;

    public List<Booking> Bookings { get; set; } = new();
}
