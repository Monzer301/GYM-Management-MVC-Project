using Gym_Management_project.Entities;

namespace Gym_Management_project.Repositories.Interfaces
{
    public interface IMemberRepo
    {
        Task<IEnumerable<Member>> GetAllMembersAsync(CancellationToken ct = default);
        Task<Member?> GetMemberByIdWithCurrentOrUpcomingMembershipAsync(int id, DateTime now, CancellationToken ct = default);
    }
}
