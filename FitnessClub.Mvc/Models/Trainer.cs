using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Mvc.Models;

public class Trainer
{
    public int Id { get; set; }

    [Display(Name = "ПІБ")]
    [Required(ErrorMessage = "Вкажіть ПІБ тренера")]
    [StringLength(100, MinimumLength = 3, ErrorMessage = "ПІБ має містити від 3 до 100 символів")]
    public string FullName { get; set; } = string.Empty;

    [Display(Name = "Спеціалізація")]
    [Required(ErrorMessage = "Вкажіть спеціалізацію")]
    [StringLength(50, ErrorMessage = "Спеціалізація не довша за 50 символів")]
    public string Specialization { get; set; } = string.Empty;

    [Display(Name = "Стаж, років")]
    [Required(ErrorMessage = "Вкажіть стаж")]
    [Range(0, 50, ErrorMessage = "Стаж має бути від 0 до 50 років")]
    public int ExperienceYears { get; set; }

    [Display(Name = "Email")]
    [Required(ErrorMessage = "Вкажіть email")]
    [EmailAddress(ErrorMessage = "Невірний формат email")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    public List<Workout> Workouts { get; set; } = new();
}
