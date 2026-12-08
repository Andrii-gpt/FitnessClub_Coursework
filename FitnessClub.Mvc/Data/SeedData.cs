using FitnessClub.Mvc.Models;

namespace FitnessClub.Mvc.Data;

public static class SeedData
{
    public static void Initialize(FitnessDbContext db, DateTime now)
    {
        if (db.Trainers.Any())
        {
            return;
        }

        var tomorrow = now.Date.AddDays(1);

        var olena = new Trainer { FullName = "Олена Коваль", Specialization = "Йога", ExperienceYears = 6, Email = "olena.koval@fitclub.ua" };
        var ihor = new Trainer { FullName = "Ігор Мельник", Specialization = "Силові тренування", ExperienceYears = 9, Email = "ihor.melnyk@fitclub.ua" };
        var daria = new Trainer { FullName = "Дарина Шевчук", Specialization = "Пілатес", ExperienceYears = 3, Email = "daria.shevchuk@fitclub.ua" };

        var anna = new Member { FullName = "Анна Бондар", Email = "anna.bondar@example.com", Phone = "+380501112233" };
        var petro = new Member { FullName = "Петро Ткаченко", Email = "petro.tkachenko@example.com", Phone = "+380672223344" };
        var maria = new Member { FullName = "Марія Лисенко", Email = "maria.lysenko@example.com", Phone = "+380933334455" };

        var morningYoga = new Workout { Title = "Ранкова йога", StartTime = tomorrow.AddHours(8), DurationMinutes = 60, Capacity = 12, Level = WorkoutLevel.Beginner, Trainer = olena };
        var strength = new Workout { Title = "Силове коло", StartTime = tomorrow.AddHours(18), DurationMinutes = 90, Capacity = 8, Level = WorkoutLevel.Advanced, Trainer = ihor };
        var pilates = new Workout { Title = "Пілатес для спини", StartTime = tomorrow.AddDays(1).AddHours(10), DurationMinutes = 45, Capacity = 10, Level = WorkoutLevel.Intermediate, Trainer = daria };
        var personal = new Workout { Title = "Персональне тренування", StartTime = tomorrow.AddDays(2).AddHours(12), DurationMinutes = 60, Capacity = 1, Level = WorkoutLevel.Intermediate, Trainer = ihor };
        var running = new Workout { Title = "Стретчинг (вже йде)", StartTime = now.AddMinutes(-10), DurationMinutes = 60, Capacity = 15, Level = WorkoutLevel.Beginner, Trainer = daria };

        db.AddRange(olena, ihor, daria, anna, petro, maria, morningYoga, strength, pilates, personal, running);
        db.AddRange(
            new Booking { Member = anna, Workout = morningYoga, BookedAt = now.AddDays(-1) },
            new Booking { Member = petro, Workout = strength, BookedAt = now.AddHours(-5) },
            new Booking { Member = maria, Workout = personal, BookedAt = now.AddHours(-2) },
            new Booking { Member = anna, Workout = running, BookedAt = now.AddDays(-2) });
        db.SaveChanges();
    }
}
