namespace FitnessClub.Mvc.Models;

public static class BusinessRules
{
    public const int MinDurationMinutes = 30;
    public const int MaxDurationMinutes = 180;
    public const int MinCapacity = 1;
    public const int MaxCapacity = 30;
    public static readonly TimeSpan OpeningTime = new(7, 0, 0);
    public static readonly TimeSpan ClosingTime = new(22, 0, 0);
    public static readonly TimeSpan CancellationDeadline = TimeSpan.FromHours(1);
}
