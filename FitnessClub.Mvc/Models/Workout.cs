using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Mvc.Models;

public class Workout
{
    public int Id { get; set; }

    [Display(Name = "Назва")]
    [Required(ErrorMessage = "Вкажіть назву тренування")]
    [StringLength(100, MinimumLength = 2, ErrorMessage = "Назва має містити від 2 до 100 символів")]
    public string Title { get; set; } = string.Empty;

    [Display(Name = "Початок")]
    [Required(ErrorMessage = "Вкажіть час початку")]
    [DataType(DataType.DateTime)]
    public DateTime StartTime { get; set; }

    [Display(Name = "Тривалість, хв")]
    [Required(ErrorMessage = "Вкажіть тривалість")]
    [Range(BusinessRules.MinDurationMinutes, BusinessRules.MaxDurationMinutes,
        ErrorMessage = "Тривалість має бути від 30 до 180 хвилин")]
    public int DurationMinutes { get; set; }

    [Display(Name = "Місткість")]
    [Required(ErrorMessage = "Вкажіть місткість")]
    [Range(BusinessRules.MinCapacity, BusinessRules.MaxCapacity,
        ErrorMessage = "Місткість має бути від 1 до 30 осіб")]
    public int Capacity { get; set; }

    [Display(Name = "Рівень")]
    public WorkoutLevel Level { get; set; }

    [Display(Name = "Тренер")]
    [Required(ErrorMessage = "Оберіть тренера")]
    [Range(1, int.MaxValue, ErrorMessage = "Оберіть тренера")]
    public int TrainerId { get; set; }

    public Trainer? Trainer { get; set; }

    public List<Booking> Bookings { get; set; } = new();

    public DateTime EndTime => StartTime.AddMinutes(DurationMinutes);

    public int FreePlaces => Capacity - Bookings.Count;
}
