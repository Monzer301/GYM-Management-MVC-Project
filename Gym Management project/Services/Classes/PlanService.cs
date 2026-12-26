using AutoMapper;
using Gym_Management_project.Entities;
using Gym_Management_project.Repositories.Classes;
using Gym_Management_project.Repositories.Interfaces;
using Gym_Management_project.Services.Interfaces;
using Gym_Management_project.ViewModels.PlanViewModels;

namespace Gym_Management_project.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepo _planRepo;
        private readonly IMembershipRepo _membershipRepo;
        private readonly IMapper _Mapper;

        public PlanService(IPlanRepo planRepo,IMembershipRepo membershipRepo,IMapper mapper)
        {
            _planRepo = planRepo;
            _membershipRepo=membershipRepo;
            _Mapper = mapper;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var Plans = await _planRepo.GetAllAsync();
            var PlansViewModel = _Mapper.Map<IEnumerable<PlanViewModel>>(Plans);
            return PlansViewModel;
        }

        public async Task<UpdatePlanViewModel?> GetPLanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetPlanByIdAsync(planId, ct);
            if (plan is null || !plan.IsActive)
            {
               return null;
            }
            var isPlanUsed = await HasActiveMembershAsync(planId,ct);
            if (isPlanUsed)
            {
                return null;
            }
            var planViewModel = _Mapper.Map<UpdatePlanViewModel>(plan);
            return planViewModel;
        }

        public async Task<bool> ToggleStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetPlanByIdAsync(id, ct);
            if(plan is null) return false;

            if (plan.IsActive && await HasActiveMembershAsync(id, ct)) return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.UtcNow;

            return await _planRepo.updateAsync(ct) > 0;
        }

        public async Task<bool> UpdatePlanAsync(int id, UpdatePlanViewModel updatedPlan, CancellationToken ct = default)
        {
            var plan = await _planRepo.GetPlanByIdAsync(id, ct);
            if (plan is null || !plan.IsActive)
            {
                return false;
            }
            bool isPlanUsed = await HasActiveMembershAsync(id, ct);
            if (isPlanUsed)
            {
                return false;
            }
            _Mapper.Map(updatedPlan, plan);
            plan.UpdatedAt = DateTime.UtcNow;
            //update in DB
            var result = await _planRepo.updateAsync(ct);
            return result > 0;
        }

        private async Task<bool> HasActiveMembershAsync(int id, CancellationToken ct)
        {
            return await _membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.UtcNow, ct);
        }
    }
}
