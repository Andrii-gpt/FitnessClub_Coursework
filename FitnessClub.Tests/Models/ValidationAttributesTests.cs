using System.ComponentModel.DataAnnotations;
using FitnessClub.Mvc.Models;

namespace FitnessClub.Tests.Models;

public class ValidationAttributesTests
{
    private static List<ValidationResult> Validate(object model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }

    [Theory]
    [InlineData("+380501112233", true)]
    [InlineData("0501112233", false)]
    [InlineData("+38050111223", false)]
    [InlineData("+3805011122334", false)]
    [InlineData("+380 50 111 22 33", false)]
    public void Member_PhoneFormat(string phone, bool isValid)
    {
        var member = new Member { FullName = "Анна Бондар", Email = "anna@example.com", Phone = phone };

        var errors = Validate(member);

        Assert.Equal(isValid, !errors.Any(e => e.MemberNames.Contains(nameof(Member.Phone))));
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("Ан", false)]
    [InlineData("Ана", true)]
    public void Trainer_FullNameLength(string name, bool isValid)
    {
        var trainer = new Trainer { FullName = name, Specialization = "Йога", ExperienceYears = 1, Email = "t@fit.ua" };

        var errors = Validate(trainer);

        Assert.Equal(isValid, !errors.Any(e => e.MemberNames.Contains(nameof(Trainer.FullName))));
    }

    [Fact]
    public void Trainer_InvalidEmail_HasError()
    {
        var trainer = new Trainer { FullName = "Олена Коваль", Specialization = "Йога", ExperienceYears = 1, Email = "olena.fit.ua" };

        var errors = Validate(trainer);

        Assert.Contains(errors, e => e.ErrorMessage == "Невірний формат email");
    }
}
