using Gym_Management_project.Entities;
using System.Linq.Expressions;

namespace Gym_Management_project.Repositories.Interfaces
{
    public interface IMembershipRepo
    {
        Task<bool> AnyAsync(Expression<Func<MemberShip,bool>> predicate, CancellationToken ct = default);
    }
}
