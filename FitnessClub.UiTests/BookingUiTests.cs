using OpenQA.Selenium;

namespace FitnessClub.UiTests;

public class BookingUiTests : UiTestBase
{
    private static DateTime Day(int daysAhead, int hour) => DateTime.Today.AddDays(daysAhead).AddHours(hour);

    [Fact]
    public void BookMember_FreePlace_AppearsInBookingsAndFreePlacesDecrease()
    {
        // Arrange
        var trainer = $"Тренер {Unique()}";
        var member = $"Клієнт {Unique()}";
        var title = $"Йога {Unique()}";
        CreateTrainer(trainer);
        CreateWorkout(title, trainer, Day(5, 9), capacity: 3);
        CreateMember(member);

        // Act
        Book(member, title);

        // Assert
        Assert.Equal("Клієнта записано на тренування", AlertText("alert-success"));
        Assert.Contains(title, RowContaining("bookings-table", member).Text);
        Open("/Workouts");
        Assert.Equal("2", RowContaining("workouts-table", title).FindElement(By.ClassName("free")).Text);
    }

    [Fact]
    public void BookMember_FullWorkout_ShowsError()
    {
        // «Персональне тренування» з початкових даних має 1 місце, і воно зайняте
        Book("Петро Ткаченко", "Персональне тренування");

        Assert.Equal("На тренування немає вільних місць", FieldError("WorkoutId"));
    }

    [Fact]
    public void BookMember_Twice_ShowsError()
    {
        // Анна Бондар уже записана на «Ранкову йогу» в початкових даних
        Book("Анна Бондар", "Ранкова йога");

        Assert.Equal("Клієнт уже записаний на це тренування", FieldError("WorkoutId"));
    }

    [Fact]
    public void BookMember_WorkoutAlreadyStarted_ShowsError()
    {
        Book("Марія Лисенко", "Стретчинг (вже йде)");

        Assert.Equal("Тренування вже почалося, запис закрито", FieldError("WorkoutId"));
    }

    [Fact]
    public void BookMember_NothingSelected_ShowsRequiredErrors()
    {
        Open("/Bookings/Create");

        Submit();

        Assert.Equal("Оберіть клієнта", FieldError("MemberId"));
        Assert.Equal("Оберіть тренування", FieldError("WorkoutId"));
    }

    [Fact]
    public void CancelBooking_MoreThanHourBefore_RemovesBooking()
    {
        // Arrange
        var trainer = $"Тренер {Unique()}";
        var member = $"Клієнт {Unique()}";
        var title = $"Пілатес {Unique()}";
        CreateTrainer(trainer);
        CreateWorkout(title, trainer, Day(6, 11));
        CreateMember(member);
        Book(member, title);

        // Act
        RowContaining("bookings-table", member).FindElement(By.ClassName("cancel-link")).Click();
        Wait.Until(d => d.FindElement(By.Id("confirm-cancel"))).Click();

        // Assert
        Assert.Equal("Запис скасовано", AlertText("alert-success"));
        Assert.False(TableContains("bookings-table", member));
    }

    [Fact]
    public void CancelBooking_WorkoutAlreadyStarted_ShowsError()
    {
        // Анна Бондар записана на «Стретчинг (вже йде)», який почався 10 хвилин тому
        Open("/Bookings");
        var row = RowContaining("bookings-table", "Стретчинг (вже йде)");
        row.FindElement(By.ClassName("cancel-link")).Click();

        Wait.Until(d => d.FindElement(By.Id("confirm-cancel"))).Click();

        Assert.Equal("Скасувати запис можна не пізніше ніж за 1 годину до початку", AlertText("alert-error"));
        Assert.True(TableContains("bookings-table", "Стретчинг (вже йде)"));
    }
}
