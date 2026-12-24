using GymMangement.BLL.Common;
using GymMangement.BLL.Services.Classes;
using GymMangement.BLL.Services.Interfaces;
using GymMangement.BLL.ViewModels.MembershipViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymMangement.PL.Controllers
{
    [Authorize]
    public class MemberShipsController : Controller
    {
        private readonly IMembershipService _membershipService;

        public MemberShipsController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var Memberships = await _membershipService.GetAllMembershipsAsync(ct);
            return View(Memberships);
        }

        #region Create 
        [HttpGet]
        public async Task<IActionResult> Create(CancellationToken ct)
        {
            await PopulateDropdownsAsync(ct);
            return View();

        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateMembershipViewModel model , CancellationToken ct)
        {
            if(!ModelState.IsValid)
            {
                await PopulateDropdownsAsync(ct);
                return View(model);
            }

            var Result =await _membershipService.CreateMembershipAsync(model, ct);
            if (Result.success)
            {
                TempData["SuccessMessage"] = "Membership created successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = Result.error;
            await PopulateDropdownsAsync(ct);
            return View(model); 
        }

        private async Task PopulateDropdownsAsync(CancellationToken ct)
        {
            ViewBag.Members = new SelectList(await _membershipService.GetMembersForDropDownAsync(ct), "Id", "Name");
            ViewBag.Plans = new SelectList(await _membershipService.GetPlansForDropDownAsync(ct), "Id", "Name");
        }

        #endregion

        [HttpPost]
        public async Task<IActionResult> Cancel(int Id , CancellationToken ct)
        {
            var result = await _membershipService.DeleteActiveMembershipAsync(Id, ct);
            TempData[result.success ? "SuccessMessage" : "ErrorMessage"] = result.success ? "Membership cancelled." : result.error;
            return RedirectToAction(nameof(Index));
        }

    }
}
