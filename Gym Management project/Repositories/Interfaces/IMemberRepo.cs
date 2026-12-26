using Gym_Management_project.Entities;
using System.Linq.Expressions;

namespace Gym_Management_project.Repositories.Interfaces
{
    public interface IMemberRepo
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default);
        Task<int> AddAysnc(Member model, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Member, bool>> expression, CancellationToken ct = default);
        Task<Member?> FirstOrDefaultAsync(Expression<Func<Member, bool>> expression, bool tracking = false, CancellationToken ct = default);
        Task<int> UpdateAysnc(CancellationToken ct= default);
        Task<int> RemoveAysnc(Member member, CancellationToken ct = default);  
    }
}
