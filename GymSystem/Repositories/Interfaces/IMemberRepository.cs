using MVC_session_2.Models;

namespace GymSystemC49.Repositories.Interfaces
{
    public interface IMemberRepository
    {
        Task<IEnumerable<Member>> GetAllMembersAsync();
        Task<Member?> GetMemberByIdAsync(int id);
        Task<int> AddMemberAsync(Member member);
        Task<int> UpdateMemberAsync(Member member);
        Task<int> DeleteMemberAsync(int id);
    }
}