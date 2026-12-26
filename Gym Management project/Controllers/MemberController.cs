using Gym_Management_project.Services.Classes;
using Gym_Management_project.Services.Interfaces;
using Gym_Management_project.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Mvc;

namespace Gym_Management_project.Controllers
{
    public class MemberController : Controller
    {
        private readonly IMemberService _memberService;

        public MemberController(IMemberService memberService)
        {
            _memberService = memberService;
        }
        
        //Get all member
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var members = await _memberService.GetAllMemberAysnc(ct);
            return View(members);
        }

        //Get member details
        public async Task<IActionResult> Details([FromRoute]int id,CancellationToken ct)
        {
            var member = await _memberService.GetMemberDetailsAysnc(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        // Get create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        //post create
        [HttpPost]
        public async Task<IActionResult> Create(CreateMemberViewModel model,CancellationToken ct)
        {
            //Check model state
            if (!ModelState.IsValid) return View(model);
            //Service
            var result = await _memberService.CreateMemberAysnc(model, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Created";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Email or Phone or date of birth is invalide");
                return View(model);
            }
            
        }
        #region Edit
        //Get Edit
        [HttpGet]
        public async Task<IActionResult> Edit([FromRoute]int id, CancellationToken ct)
        {
            var member =await _memberService.GetMemberToUpdateAsync(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        public async Task<IActionResult> Edit([FromRoute]int id,UpdateMemberViewModel model,CancellationToken ct)
        {
            //model state
            if (!ModelState.IsValid)
                return View(model);

            var result=await _memberService.UpdateMemberAysnc(id, model, ct);
            if(result)
            {
                TempData["SuccessMessage"] = "Member Updated";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Failed to update member");
                return View(model);
            }
            //service
            //true or false
        }

        #endregion
        #region Delete
        [HttpGet]
        public async Task<ActionResult> Delete([FromRoute] int id,CancellationToken ct) 
        {
            var member = await _memberService.GetMemberDetailsAysnc(id, ct);
            if(member is null)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            return View(member);
        }

        [HttpPost]
        [ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirm([FromRoute]int id,CancellationToken ct)
        {
            if(id<=0)
            {
                TempData["ErrorMessage"] = "Member not found";
                return RedirectToAction(nameof(Index));
            }
            var result = await _memberService.RemoveMemberAysnc(id, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Member Deleted";
                return RedirectToAction(nameof(Index));
            }
            else
            {
                TempData["ErrorMessage"] = "Can not delete this member";
                return RedirectToAction(nameof(Index));
            }

        }
        #endregion
    }
}
