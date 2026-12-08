using FitnessClub.Mvc.Models;
using FitnessClub.Mvc.Repositories;

namespace FitnessClub.Mvc.Services;

public class MemberService : IMemberService
{
    private readonly IMemberRepository _members;

    public MemberService(IMemberRepository members) => _members = members;

    public Task<List<Member>> GetAllAsync() => _members.GetAllAsync();

    public Task<Member?> GetByIdAsync(int id) => _members.GetByIdAsync(id);

    public async Task<Result> CreateAsync(Member member)
    {
        member.Email = member.Email.Trim();
        if (await _members.GetByEmailAsync(member.Email) is not null)
        {
            return Result.Fail(Messages.DuplicateEmail, nameof(Member.Email));
        }

        await _members.AddAsync(member);
        return Result.Ok();
    }

    public async Task<Result> UpdateAsync(Member member)
    {
        member.Email = member.Email.Trim();
        var sameEmail = await _members.GetByEmailAsync(member.Email);
        if (sameEmail is not null && sameEmail.Id != member.Id)
        {
            return Result.Fail(Messages.DuplicateEmail, nameof(Member.Email));
        }

        await _members.UpdateAsync(member);
        return Result.Ok();
    }

    public async Task<Result> DeleteAsync(int id)
    {
        var member = await _members.GetByIdAsync(id);
        if (member is null)
        {
            return Result.Fail(Messages.MemberNotFound);
        }

        await _members.DeleteAsync(member);
        return Result.Ok();
    }
}
