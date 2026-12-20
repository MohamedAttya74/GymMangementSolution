using GymMangement.BLL.Services.Interfaces;
using GymMangement.BLL.ViewModels.MemberViewModels;
using GymMangement.BLL.ViewModels.TrainerViewModels;
using GymMangement.DAL.Data.Models;
using GymMangement.DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System.Diagnostics;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace GymMangement.PL.Controllers
{
    [Authorize(Roles ="SuperAdmin")]
    public class TrainerController : Controller
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }


        //   Index() - Trainer listing page 
        // GET/BaseURL/Trainer/Index 
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var Trainers = await _trainerService.GetAllTrainersAsync(ct);
            return View(Trainers);
        }

        // GET/BaseURL/ Trainer/Details/Id 
        // Details(int id) - Trainer profile page 
        [HttpGet]
        public async Task<IActionResult> Details(int Id, CancellationToken ct)
        {
            var Trainer = await _trainerService.GetTrainerDetailsAsync(Id, ct);
            if (Trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }
            return View(Trainer);
        }

        #region Create

        // ● Create() - Show trainer registration form 
        // GET/BaseURL/Trainers/Create
        [HttpGet]
        public IActionResult Create() => View();


        //● CreateTrainer() - Form submission handler
        //Post/BaseURL/Trainers/CreateTrainer {Trainer}
        [HttpPost]
        public async Task<IActionResult> Create(CreateTrainerViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var result = await _trainerService.CreateTrainerAsync(model, ct);
            if (result)
            {
                TempData["SuccessMessage"] = "Trainer Created Successfully";
                return RedirectToAction(nameof(Index));
            }
            else
                TempData["ErrorMessage"] = "Trainer Failed Create ";

            return View(model);


        }
        #endregion


        #region Edit 
        // GET/BaseURL/ Trainers/Edit/{id}
        // Edit(int id) - Edit form display 
        [HttpGet]
        public async Task<IActionResult> Edit(int Id , CancellationToken ct)
        {
            var Trainer = await _trainerService.GetTrainerToUpdateAsync(Id, ct);
            if (Trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }
             return View(Trainer);

        }

        // Edit() - Update handler
        // POST/BaseURL/Trainers/Edit/{Trainer}

        [HttpPost]
        public async Task<IActionResult> Edit(int Id , TrainerToUpdateViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid) return View(model);

            var Result = await _trainerService.UpdateTrainerDetailsAsync(Id, model, ct);
            if (Result)
            {
                TempData["SuccessMessage"] = "Trainer updated successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = "Trainer Failed Edit ";
            return View(model);
        }
        #endregion


        #region Delete 
        // GET/BaseURL/Trainer/Delete/{id}
        // Delete(int id) - Shows Deletion confirmation page 
        [HttpGet]
        public async Task<IActionResult> Delete(int Id , CancellationToken ct)
        {
            var trainer = await _trainerService.GetTrainerDetailsAsync(Id, ct);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not found.";
                return RedirectToAction(nameof(Index));
            }
            return View();
        }



        // DeleteConfirmed(int id) - Processes Deletion
        //   POST/BaseURL/Trainer/DeleteConfirmed { Trainer }
        [HttpPost]
        public async Task<IActionResult> DeleteConfirmed(int Id , CancellationToken ct)
        {
            var Result = await _trainerService.RemoveTrainerAsync(Id, ct);
            if (Result)
            {
                TempData["SuccessMessage"] = "Trainer Deleted successfully.";
                return RedirectToAction(nameof(Index));
            }
            TempData["ErrorMessage"] = "Trainer Failed Delete ";
            return RedirectToAction(nameof(Index));
        }


        #endregion


    }
}
