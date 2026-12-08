using FitnessClub.Mvc.Models;

namespace FitnessClub.Mvc.Services;

public interface IMemberService
{
    Task<List<Member>> GetAllAsync();
    Task<Member?> GetByIdAsync(int id);
    Task<Result> CreateAsync(Member member);
    Task<Result> UpdateAsync(Member member);
    Task<Result> DeleteAsync(int id);
}
