using Gym_Management_project.Services.Interfaces;
using Gym_Management_project.ViewModels.TrainerViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Management_project.Controllers
{
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(ct);
            return View(trainers);
        }

        public async Task<IActionResult> Details([FromRoute] int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer is null) return TrainerNotFound();
            return View(trainer);
        }

        #region Create
        [HttpGet]
        public IActionResult Create() => View();

        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _trainerService.CreateTrainerAsync(model, ct))
            {
                TempData["SuccessMessage"] = "Trainer Created";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Email or Phone or date of birth is invalid");
            return View(model);
        }
        #endregion

        #region Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute] int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerToUpdateAsync(id, ct);
            if (trainer is null) return TrainerNotFound();
            return View(trainer);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute] int id, UpdateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            if (await _trainerService.UpdateTrainerAsync(id, model, ct))
            {
                TempData["SuccessMessage"] = "Trainer Updated";
                return RedirectToAction(nameof(Index));
            }

            ModelState.AddModelError(string.Empty, "Failed to update trainer");
            return View(model);
        }
        #endregion

        #region Delete
        [HttpGet]
        public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(id, ct);
            if (trainer is null) return TrainerNotFound();
            return View(trainer);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm([FromRoute] int id, CancellationToken ct)
        {
            if (await _trainerService.RemoveTrainerAsync(id, ct))
                TempData["SuccessMessage"] = "Trainer Deleted";
            else
                TempData["ErrorMessage"] = "Can not delete this trainer";

            return RedirectToAction(nameof(Index));
        }
        #endregion

        private IActionResult TrainerNotFound()
        {
            TempData["ErrorMessage"] = "Trainer Not Found";
            return RedirectToAction(nameof(Index));
        }
    }
}
