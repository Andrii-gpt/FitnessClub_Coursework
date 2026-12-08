using FitnessClub.Mvc.Data;
using FitnessClub.Mvc.Models;
using Microsoft.EntityFrameworkCore;

namespace FitnessClub.Mvc.Repositories;

public class MemberRepository : IMemberRepository
{
    private readonly FitnessDbContext _db;

    public MemberRepository(FitnessDbContext db) => _db = db;

    public Task<List<Member>> GetAllAsync() =>
        _db.Members.Include(m => m.Bookings).OrderBy(m => m.FullName).ToListAsync();

    public Task<Member?> GetByIdAsync(int id) =>
        _db.Members.Include(m => m.Bookings).ThenInclude(b => b.Workout)
            .FirstOrDefaultAsync(m => m.Id == id);

    public Task<Member?> GetByEmailAsync(string email)
    {
        var normalized = email.Trim().ToLower();
        return _db.Members.AsNoTracking().FirstOrDefaultAsync(m => m.Email.ToLower() == normalized);
    }

    public async Task AddAsync(Member member)
    {
        _db.Members.Add(member);
        await _db.SaveChangesAsync();
    }

    public async Task UpdateAsync(Member member)
    {
        _db.Members.Update(member);
        await _db.SaveChangesAsync();
    }

    public async Task DeleteAsync(Member member)
    {
        _db.Members.Remove(member);
        await _db.SaveChangesAsync();
    }
}
