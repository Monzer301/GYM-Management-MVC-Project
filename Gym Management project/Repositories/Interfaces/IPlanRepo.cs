using Gym_Management_project.Entities;

namespace Gym_Management_project.Repositories.Interfaces
{
    public interface IPlanRepo
    {
        Task<IEnumerable<Plan>> GetAllAsync(CancellationToken Ct = default);
        Task<Plan?> GetPlanByIdAsync(int id, CancellationToken ct = default);
        Task<int> updateAsync( CancellationToken ct = default);

    }
}
