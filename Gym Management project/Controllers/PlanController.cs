using Gym_Management_project.Context;
using Gym_Management_project.Entities;
using Gym_Management_project.Repositories.Classes;
using Gym_Management_project.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_project.Controllers
{
    public class PlanController : Controller
    {
        private readonly AppDbContect _dbContext;
        private readonly IPlanRepo _planRepo;
        private readonly IMembershipRepo _membershipRepo;

        //DI
        public PlanController(AppDbContect dbContext, IPlanRepo planRepo, IMembershipRepo membershipRepo)
        {
            _dbContext = dbContext;
            _planRepo = planRepo;
            _membershipRepo = membershipRepo;
        }
        public async Task<IActionResult> Index()
        {
            var Plans = await _planRepo.GetAllAsync();

            return View(Plans);
        }

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute]int id,CancellationToken ct)
        {
            if (id <= 0)
            { return RedirectToAction(nameof(Index)); }
            var plan = await _planRepo.GetPlanByIdAsync(id, ct);
            if (plan == null)
            { return RedirectToAction(nameof(Index)); }
            if(!plan.IsActive)
                return RedirectToAction(nameof(Index));
            //Membership
            var hasActiveMembership = await _membershipRepo.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.UtcNow, ct);
            if (hasActiveMembership)
                 return RedirectToAction(nameof(Index));

            return View(plan);
        }

        #endregion
    }
}
