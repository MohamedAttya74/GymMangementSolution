using GymMangement.BLL.Services.Interfaces;
using GymMangement.BLL.ViewModels.PlanViewModels;
using GymMangement.DAL.Data.DbContexts;
using GymMangement.DAL.Data.Models;
using GymMangement.DAL.Repositories.Classes;
using GymMangement.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GymMangement.Controllers
{
    [Authorize]
    public class PlansController : Controller
    {
        private readonly IPlanService _planService;

        public PlansController(IPlanService planService)
        {
            _planService = planService;
        }

        // Index Action 
        // GET/BaseURL/Plans/Index 
        public async Task<IActionResult> Index( CancellationToken ct)
        {
            var Plans = await _planService.GetAllPlansAsync(ct);
            return View(Plans);
        }

        // Details Action
        // GET/BaseURL/Plans/Details/1
        public async Task<IActionResult> Details(int id, CancellationToken ct)
        {
            var Plan = await _planService.GetPlanByIdAsync(id, ct);

            if (Plan == null)
            {
                TempData["ErrorMessage"] = " Plan Not Found";
                return RedirectToAction(nameof(Index));
            }
            else
                return View(Plan);
        }

        //  Plan edit form 
        //GET/BaseURL/Plans/Edit/id
        [HttpGet]
        public async Task<IActionResult> Edit(int Id, CancellationToken ct)
        {
            var Plan = await _planService.GetPlanToUpdateAsync(Id, ct);
            if(Plan is null )
            {
                TempData["ErrorMessage"] = " Plan Cannot be Edited (Not Found ,  InActive , or Has Active Membership).";
                return RedirectToAction(nameof(Index));
            }
            return View(Plan); 
        }


        //  Plan edit form 
        //post/BaseURL/Plans/Edit
        [HttpPost]
        public async Task<IActionResult> Edit ([FromRoute] int Id , UpdatePlanViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);
            var Result = await _planService.UpdateToPlanAsync(Id, model, ct);
            if (Result)
                TempData["SuccessMessage"] = " Plan Updated Successfully"; 
            else
                TempData["ErrorMessage"] = " Plan Failed To Update ";

            return RedirectToAction(nameof(Index)); 
        }

        //  Toggle plan active status 
        [HttpPost]
        public async Task<IActionResult> Activate(int Id , CancellationToken ct)
        {
            var Paln = await _planService.ToggleActivationِAsync(Id, ct); 
            if(Paln)
                TempData["SuccessMessage"] = " Plan Status Changed ";
            else
                TempData["ErrorMessage"] = "  Failed To Toggle Plan Status ";

            return RedirectToAction(nameof(Index));
        }
    }
}
