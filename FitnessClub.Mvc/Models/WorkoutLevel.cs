using System.ComponentModel.DataAnnotations;

namespace FitnessClub.Mvc.Models;

public enum WorkoutLevel
{
    [Display(Name = "Початковий")]
    Beginner,
    [Display(Name = "Середній")]
    Intermediate,
    [Display(Name = "Просунутий")]
    Advanced
}
