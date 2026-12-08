using OpenQA.Selenium;

namespace FitnessClub.UiTests;

public class TrainerUiTests : UiTestBase
{
    [Fact]
    public void CreateTrainer_ValidData_AppearsInList()
    {
        // Arrange
        var name = $"Тренер {Unique()}";

        // Act
        CreateTrainer(name);

        // Assert
        Assert.Contains(name, AlertText("alert-success"));
        Assert.True(TableContains("trainers-table", name));
    }

    [Fact]
    public void CreateTrainer_EmptyForm_ShowsRequiredErrors()
    {
        Open("/Trainers/Create");
        Driver.FindElement(By.Id("ExperienceYears")).Clear();

        Submit();

        Assert.Equal("Вкажіть ПІБ тренера", FieldError("FullName"));
        Assert.Equal("Вкажіть спеціалізацію", FieldError("Specialization"));
        Assert.Equal("Вкажіть email", FieldError("Email"));
        Assert.EndsWith("/Trainers/Create", Driver.Url);
    }

    [Fact]
    public void CreateTrainer_InvalidEmailAndExperience_ShowsErrors()
    {
        Open("/Trainers/Create");
        Type("FullName", "Тестовий Тренер");
        Type("Specialization", "Йога");
        Type("ExperienceYears", "70");
        Type("Email", "olena.fitclub.ua");

        Submit();

        Assert.Equal("Невірний формат email", FieldError("Email"));
        Assert.Equal("Стаж має бути від 0 до 50 років", FieldError("ExperienceYears"));
    }

    [Fact]
    public void DeleteTrainer_WithFutureWorkouts_ShowsErrorAndKeepsTrainer()
    {
        // Arrange: «Ігор Мельник» з початкових даних має заплановані тренування
        Open("/Trainers");
        RowContaining("trainers-table", "Ігор Мельник").FindElement(By.ClassName("delete-link")).Click();

        // Act
        Wait.Until(d => d.FindElement(By.Id("confirm-delete"))).Click();

        // Assert
        Assert.Equal("Не можна видалити тренера, у якого є заплановані тренування", AlertText("alert-error"));
        Assert.True(TableContains("trainers-table", "Ігор Мельник"));
    }

    [Fact]
    public void DeleteTrainer_WithoutWorkouts_RemovesFromList()
    {
        var name = $"Тренер {Unique()}";
        CreateTrainer(name);

        RowContaining("trainers-table", name).FindElement(By.ClassName("delete-link")).Click();
        Wait.Until(d => d.FindElement(By.Id("confirm-delete"))).Click();

        Assert.Equal("Тренера видалено", AlertText("alert-success"));
        Assert.False(TableContains("trainers-table", name));
    }
}
