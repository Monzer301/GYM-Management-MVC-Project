using Gym_Management_project.Context;
using Gym_Management_project.Entities;
using Gym_Management_project.Repositories.Classes;
using Gym_Management_project.Repositories.Interfaces;
using Gym_Management_project.Services.Interfaces;
using Gym_Management_project.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_project.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanService _planServise;

        //DI
        public PlanController(IPlanService planService)
        {
            _planServise=planService;
        }
        public async Task<IActionResult> Index()
        {
            var PlansViewModel = await _planServise.GetAllPlansAsync();
            return View(PlansViewModel);
        }

        #region Edit
        [HttpGet] 
        public async Task<IActionResult> Edit([FromRoute]int id,CancellationToken ct)
        {
          if(id<=0)
            {
                TempData["ErrorMessage"]= "Plan can not be edited because the plan id is invalid";
                return RedirectToAction(nameof(Index));
            }
            var planResult = await _planServise.GetPLanToUpdateAsync(id);
            if (planResult is null)
            {
                TempData["ErrorMessage"] = "This plan can not be Edited";
                return RedirectToAction(nameof(Index));
            }
            return View(planResult);

        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdatePlanViewModel updatedPlan,CancellationToken ct)
        {
            //validate data[model state]
            if (!ModelState.IsValid)
                return View(updatedPlan);
           var UpdatedPlanResult= await _planServise.UpdatePlanAsync(id,updatedPlan);
            if (!UpdatedPlanResult)
            {
                ModelState.AddModelError(string.Empty, "Plan failed to update");
                return View(updatedPlan);
            }
            else
            {
                TempData["SuccessMessage"] = "plan updated Successfully";
                return RedirectToAction(nameof(Index));
            }
        }

        #endregion

        [HttpPost]
       public async Task<IActionResult> ToggleStatus([FromRoute]int id,CancellationToken ct)
        {
            var result = await _planServise.ToggleStatusAsync(id, ct);
            if (result)
                TempData["SuccessMessage"] = "Plan status changed";
            else
                TempData["ErrorMessage"] = "Failes to change plan status";
            return RedirectToAction(nameof(Index));
        }
    }
}
