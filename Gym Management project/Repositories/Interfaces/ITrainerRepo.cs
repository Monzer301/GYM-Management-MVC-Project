using Gym_Management_project.Entities;
using System.Linq.Expressions;

namespace Gym_Management_project.Repositories.Interfaces
{
    public interface ITrainerRepo
    {
        Task<IEnumerable<Trainer>> GetAllAsync(CancellationToken ct = default);
        Task<Trainer?> FirstOrDefaultAsync(Expression<Func<Trainer, bool>> expression, bool tracking = false, CancellationToken ct = default);
        Task<bool> AnyAsync(Expression<Func<Trainer, bool>> expression, CancellationToken ct = default);
        Task<bool> HasSessionsAsync(int trainerId, CancellationToken ct = default);
        Task<int> AddAsync(Trainer trainer, CancellationToken ct = default);
        Task<int> UpdateAsync(CancellationToken ct = default);
        Task<int> RemoveAsync(Trainer trainer, CancellationToken ct = default);

    }
}
