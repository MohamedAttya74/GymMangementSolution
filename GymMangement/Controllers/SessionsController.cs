using GymMangement.BLL.Services.Interfaces;
using GymMangement.BLL.ViewModels.SessionsViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymMangement.PL.Controllers
{
    public class SessionsController : Controller
    {
        private readonly ISessionService _sessionService;

        public SessionsController(ISessionService sessionService)
        {
            _sessionService = sessionService;
        }

        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var Sessions = await _sessionService.GetAllSessionsAsync(ct);
            return View(Sessions);
        }

        #region Create

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            await PopulateDropDown();
            return View();

        }

        [HttpPost]
        public async Task<IActionResult> Create (CreateSessionViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await PopulateDropDown();
                return View(model);
            }
            var Session = await  _sessionService.CreateSessionAsync(model, ct); 
            if(Session)
            {
                TempData["SuccessMessage"] = "Session Created Successfully";
                return RedirectToAction("Index");
            }
            TempData["ErrorMessage"] = "Session Creation Failed";
            await PopulateDropDown();
            return View(model);
        }
        private async Task PopulateDropDown()
        {
            ViewBag.Trainers = new SelectList(await _sessionService.GetTrainersForDropDownAsync(), "Id", "Name");
            ViewBag.Categories = new SelectList(await _sessionService.GetCategoriesForDropDownAsync(), "Id", "CategoryName");
        }
       
        #endregion
    }
}
