namespace FitnessClub.Mvc.Services;

public static class Messages
{
    public const string TrainerNotFound = "Тренера не знайдено";
    public const string TrainerHasFutureWorkouts = "Не можна видалити тренера, у якого є заплановані тренування";
    public const string WorkoutNotFound = "Тренування не знайдено";
    public const string WorkoutInPast = "Початок тренування має бути в майбутньому";
    public const string OutsideWorkingHours = "Тренування має проходити з 07:00 до 22:00";
    public const string InvalidDuration = "Тривалість має бути від 30 до 180 хвилин";
    public const string InvalidCapacity = "Місткість має бути від 1 до 30 осіб";
    public const string TrainerBusy = "Тренер уже веде інше тренування в цей час";
    public const string CapacityBelowBookings = "Місткість не може бути меншою за кількість записів";
    public const string MemberNotFound = "Клієнта не знайдено";
    public const string DuplicateEmail = "Клієнт з таким email уже існує";
    public const string WorkoutFull = "На тренування немає вільних місць";
    public const string AlreadyBooked = "Клієнт уже записаний на це тренування";
    public const string WorkoutStarted = "Тренування вже почалося, запис закрито";
    public const string BookingNotFound = "Запис не знайдено";
    public const string CancellationTooLate = "Скасувати запис можна не пізніше ніж за 1 годину до початку";
}
