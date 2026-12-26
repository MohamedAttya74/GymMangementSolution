using GymMangement.BLL.Common;
using GymMangement.BLL.Services.Interfaces;
using GymMangement.BLL.ViewModels.BookingViewModels;
using GymMangement.DAL.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymMangement.PL.Controllers
{
    [Authorize]
    public class BookingController : Controller
    {
        private readonly IBookingService _bookingService;

        public BookingController(IBookingService bookingService)
        {
            _bookingService = bookingService;
        }
        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct)
        {
            var Bookings = await _bookingService.GetAllSessionsAsync(ct);
            return View(Bookings);
        }

        [HttpGet]
        public async Task<IActionResult> GetMembersForUpcomingSession(int Id , CancellationToken ct)
        {
            var MembersForUpcomingSession = await _bookingService.GetMembersForUpcomingBySessionIdAsync(Id, ct);
            return View(MembersForUpcomingSession);
        }

        [HttpGet]
        public async Task<IActionResult> GetMembersForOngoingSessions(int Id , CancellationToken ct)
        {
            var MembersForUpcomingSession = await _bookingService.GetMembersForOngoingBySessionIdAsync(Id, ct);
            return View(MembersForUpcomingSession);
        }

        [HttpGet]
        public async Task<IActionResult> Create(int Id ,CancellationToken ct)
        {
            var members = await _bookingService.GetMemberForDropDownAsync(Id, ct);
            ViewBag.Members = new SelectList(members, "Id", "Name");
            ViewBag.SessionId = Id;
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateBookingViewModel model , CancellationToken ct)
        {
            if (!ModelState.IsValid)
                return View(model);
            var result =await _bookingService.CreateNewBookingAsync(model, ct);
            TempData[result.success ? "SuccessMessage" : "ErrorMessage"] =  result.success ? "Booking created successfully." : result.error;

            return RedirectToAction(nameof(GetMembersForUpcomingSession), new { id = model.SessionId });

        }

        [HttpPost]
        public async Task<IActionResult> Cancel(int memberId , int sessionId , CancellationToken ct)
        {
            var result = await _bookingService.CancelBookingAsync(memberId, sessionId, ct);
            TempData[result.success ? "SuccessMessage" : "ErrorMessage"] = result.success ? "Booking cancelled successfully." : result.error;
            return RedirectToAction(nameof(GetMembersForUpcomingSession), new { id = sessionId });
        }

        [HttpPost]
        public async Task<IActionResult> Attended(int memberId , int sessionId ,CancellationToken ct)
        {
            var result = await _bookingService.MarkAttendedAsync(memberId, sessionId, ct);
            TempData[result.success ? "SuccessMessage" : "ErrorMessage"] = result.success ? "Attendance recorded." : result.error;
            return RedirectToAction(nameof(GetMembersForOngoingSessions), new { id = sessionId });
        }
    }
}
