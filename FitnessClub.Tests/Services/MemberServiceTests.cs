using FitnessClub.Mvc.Models;
using FitnessClub.Mvc.Repositories;
using FitnessClub.Mvc.Services;
using Moq;

namespace FitnessClub.Tests.Services;

public class MemberServiceTests
{
    private readonly Mock<IMemberRepository> _members = new();
    private readonly MemberService _service;

    public MemberServiceTests() => _service = new MemberService(_members.Object);

    [Fact]
    public async Task CreateAsync_NewEmail_Saves()
    {
        var member = new Member { FullName = "Анна Бондар", Email = "anna@example.com", Phone = "+380501112233" };

        var result = await _service.CreateAsync(member);

        Assert.True(result.Succeeded);
        _members.Verify(r => r.AddAsync(member), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_DuplicateEmail_Fails()
    {
        // Arrange: репозиторій шукає email без урахування регістру
        _members.Setup(r => r.GetByEmailAsync("ANNA@example.com"))
            .ReturnsAsync(new Member { Id = 1, Email = "anna@example.com" });
        var member = new Member { FullName = "Інша Анна", Email = " ANNA@example.com ", Phone = "+380501112233" };

        // Act
        var result = await _service.CreateAsync(member);

        // Assert
        Assert.False(result.Succeeded);
        Assert.Equal(Messages.DuplicateEmail, result.Error);
        Assert.Equal(nameof(Member.Email), result.Field);
        _members.Verify(r => r.AddAsync(It.IsAny<Member>()), Times.Never);
    }

    [Fact]
    public async Task UpdateAsync_KeepsOwnEmail_Succeeds()
    {
        _members.Setup(r => r.GetByEmailAsync("anna@example.com"))
            .ReturnsAsync(new Member { Id = 1, Email = "anna@example.com" });
        var member = new Member { Id = 1, FullName = "Анна Бондар", Email = "anna@example.com", Phone = "+380501112233" };

        var result = await _service.UpdateAsync(member);

        Assert.True(result.Succeeded);
        _members.Verify(r => r.UpdateAsync(member), Times.Once);
    }

    [Fact]
    public async Task UpdateAsync_EmailOfAnotherMember_Fails()
    {
        _members.Setup(r => r.GetByEmailAsync("petro@example.com"))
            .ReturnsAsync(new Member { Id = 2, Email = "petro@example.com" });
        var member = new Member { Id = 1, FullName = "Анна Бондар", Email = "petro@example.com", Phone = "+380501112233" };

        var result = await _service.UpdateAsync(member);

        Assert.False(result.Succeeded);
        Assert.Equal(Messages.DuplicateEmail, result.Error);
    }
}
