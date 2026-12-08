namespace FitnessClub.UiTests;

public class MemberUiTests : UiTestBase
{
    [Fact]
    public void CreateMember_ValidData_AppearsInList()
    {
        var name = $"Клієнт {Unique()}";

        CreateMember(name);

        Assert.Contains(name, AlertText("alert-success"));
        Assert.True(TableContains("members-table", name));
    }

    [Fact]
    public void CreateMember_InvalidPhone_ShowsError()
    {
        Open("/Members/Create");
        Type("FullName", "Олег Петренко");
        Type("Email", $"oleg{Unique()}@example.com");
        Type("Phone", "0501234567");

        Submit();

        Assert.Equal("Телефон у форматі +380XXXXXXXXX", FieldError("Phone"));
    }

    [Fact]
    public void CreateMember_DuplicateEmail_ShowsError()
    {
        // Arrange: email уже є в початкових даних, вводимо його великими літерами
        Open("/Members/Create");
        Type("FullName", "Друга Анна");
        Type("Email", "ANNA.BONDAR@example.com");
        Type("Phone", "+380507654321");

        // Act
        Submit();

        // Assert
        Assert.Equal("Клієнт з таким email уже існує", FieldError("Email"));
    }
}
