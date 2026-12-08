using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Mvc.Models;

public class Booking
{
    public int Id { get; set; }

    [Display(Name = "Клієнт")]
    [Required(ErrorMessage = "Оберіть клієнта")]
    [Range(1, int.MaxValue, ErrorMessage = "Оберіть клієнта")]
    public int MemberId { get; set; }

    public Member? Member { get; set; }

    [Display(Name = "Тренування")]
    [Required(ErrorMessage = "Оберіть тренування")]
    [Range(1, int.MaxValue, ErrorMessage = "Оберіть тренування")]
    public int WorkoutId { get; set; }

    public Workout? Workout { get; set; }

    [Display(Name = "Дата запису")]
    public DateTime BookedAt { get; set; }
}
