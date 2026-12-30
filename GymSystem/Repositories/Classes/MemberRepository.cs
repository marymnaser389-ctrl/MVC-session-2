
using GymSystemC49.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using MVC_session_2.Models;
using MVC_session_2.MyGymDbContext;

namespace GymSystemC49.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _context;

        public MemberRepository(GymDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Member>> GetAllMembersAsync()
        {
            return await _context.Members.AsNoTracking().ToListAsync();
        }

        public async Task<Member?> GetMemberByIdAsync(int id)
        {
            return await _context.Members.FindAsync(id);
        }

        public async Task<int> AddMemberAsync(Member member)
        {
            _context.Members.Add(member);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> UpdateMemberAsync(Member member)
        {
            _context.Members.Update(member);
            return await _context.SaveChangesAsync();
        }

        public async Task<int> DeleteMemberAsync(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member is null) return 0;

            _context.Members.Remove(member);
            return await _context.SaveChangesAsync();
        }
    }
}