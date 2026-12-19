using Gym_Management_project.Services.Classes;
using Gym_Management_project.Services.Interfaces;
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
    }
}
