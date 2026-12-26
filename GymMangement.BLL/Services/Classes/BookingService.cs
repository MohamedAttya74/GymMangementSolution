using AutoMapper;
using GymMangement.BLL.Common;
using GymMangement.BLL.Services.Interfaces;
using GymMangement.BLL.ViewModels.BookingViewModels;
using GymMangement.BLL.ViewModels.MembershipViewModels;
using GymMangement.BLL.ViewModels.SessionsViewModels;
using GymMangement.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.BLL.Services.Classes
{
    public class BookingService : IBookingService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public BookingService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }


        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var bookings = await _unitOfWork.SessionRepository.GetAllSessionsWithTrainerAndCategory(s => s.EndDate >= DateTime.Now, ct);

            if (!bookings.Any()) return null!;
            var MappedSessions = _mapper.Map<IEnumerable<SessionViewModel>>(bookings);
            foreach (var session in MappedSessions)
            {
                session.AvailableSlots = session.Capacity - await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(session.Id, ct);
            }
            return MappedSessions;

        }
        public async Task<IEnumerable<MemberForSessionViewModel>> GetMembersForOngoingBySessionIdAsync(int sessionId, CancellationToken ct = default)
        {
            var bookings = await _unitOfWork.BookingRepository.GetBySessionIdAsync(sessionId, ct);

            return bookings.Select(b => new MemberForSessionViewModel
            {
                MemberId = b.MemberId,
                MemberName = b.Member.Name,
                SessionId = b.SessionId,
                BookingDate = b.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                IsAttended = b.IsAttended
            }).ToList();


        }
        public async Task<IEnumerable<MemberForSessionViewModel>> GetMembersForUpcomingBySessionIdAsync(int sessionId, CancellationToken ct = default)
        {
            var Bookings = await _unitOfWork.BookingRepository.GetBySessionIdAsync(sessionId, ct);
            return Bookings.Select(b => new MemberForSessionViewModel
            {
                MemberId = b.MemberId,
                MemberName = b.Member.Name,
                BookingDate = b.CreatedAt.ToString("yyyy-MM-dd HH:mm"),
                SessionId = b.SessionId
            }).ToList();
        }
        public async Task<IEnumerable<MemberSelectListViewModel>> GetMemberForDropDownAsync(int sessionId, CancellationToken ct = default)
        {
            var booking = await _unitOfWork.BookingRepository.GetAllAsync(x => x.SessionId == sessionId);

            var bookedMemberIds = booking.Select(x => x.MemberId);

            var availableMembers = await _unitOfWork.GetRepository<Member>() .GetAllAsync(x => !bookedMemberIds.Contains(x.Id));

            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(availableMembers);
        }
        public async Task<Result> CreateNewBookingAsync(CreateBookingViewModel model, CancellationToken ct = default)
        {
            var sesssion = await _unitOfWork.SessionRepository.GetByIdAsync(model.SessionId, ct);
            if (sesssion is null)
                return Result.NotFound("Session Is Not Found");

            if (sesssion.StartDate <= DateTime.Now)
                return Result.Fail("Cannot book a session that has already started.");

            var hasActiveMembership = await _unitOfWork.MembershipRepository.AnyAsync(m => m.MemberId == model.MemberId && m.EndDate > DateTime.Now, ct);
            if (!hasActiveMembership)
                return Result.Fail("Member does not have an active membership.");

            // Prevent double-booking the same member into the same session.
            var alreadyBooked = await _unitOfWork.BookingRepository.AnyAsync(b => b.MemberId == model.MemberId && b.SessionId == model.SessionId, ct);
            if (alreadyBooked)
                return Result.Fail("Member is already booked for this session.");

            var booked = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(model.SessionId, ct);
            if (booked >= sesssion.Capacity)
                return Result.Fail("Session is full.");

            _unitOfWork.BookingRepository.Add(new Booking
            {
                MemberId = model.MemberId,
                SessionId = model.SessionId,
                IsAttended = false,
                CreatedAt = DateTime.Now,
            });

            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed To Book Session");

        }
        public async Task<Result> CancelBookingAsync(int memberId, int sessionId, CancellationToken ct = default)
        {
            var session = await _unitOfWork.SessionRepository.GetByIdAsync(sessionId, ct);

            if (session is null)
                return Result.NotFound("Session not found.");

            if (session.StartDate <= DateTime.Now)
                return Result.Fail("Cannot cancel a booking for a session that has already started.");

            var booking = await _unitOfWork.BookingRepository.FirstOrDefaultAsync(b => b.SessionId == sessionId && b.MemberId == memberId, true, ct);
            if (booking is null)
                return Result.NotFound("Booking not found.");

            _unitOfWork.BookingRepository.Delete(booking);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Booking Cancel Failed");
        }
        public async Task<Result> MarkAttendedAsync(int memberId, int sessionId, CancellationToken ct = default)
        {
            var booking = await _unitOfWork.BookingRepository.FirstOrDefaultAsync(m => m.MemberId == memberId && m.SessionId == sessionId, true, ct);
            if (booking is null)
                return Result.NotFound("Booking Not Found.");


            booking.IsAttended = true;
            booking.UpdatedAt = DateTime.Now;
            _unitOfWork.BookingRepository.Update(booking);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed to Mark As Attended");


        }
    }
}
