using Gym_Management_project.Context;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Gym_Management_project.Controllers
{
    public class PlanController : Controller
    {
        private AppDbContect DbContext = new AppDbContect();
        public async Task<IActionResult> Index()
        {
            var Plans = await DbContext.Plans.ToListAsync();

            return View(Plans);
        }
    }
}
