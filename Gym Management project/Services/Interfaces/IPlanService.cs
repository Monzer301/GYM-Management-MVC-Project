using Gym_Management_project.ViewModels.PlanViewModels;

namespace Gym_Management_project.Services.Interfaces
{
    public interface IPlanService
    {
        //Get all PLans
        Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);
        //Get PLan to Update
        Task<UpdatePlanViewModel?> GetPLanToUpdateAsync(int  planId, CancellationToken ct = default);
        //Update Plan
        Task<bool> UpdatePlanAsync(int id,UpdatePlanViewModel UpdatedPlan,CancellationToken ct = default);
        //toggle status
        Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default);
    }
}
