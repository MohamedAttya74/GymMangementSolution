using GymMangement.BLL.Services.Interfaces;
using GymMangement.BLL.ViewModels.SessionsViewModels;
using GymMangement.DAL.Data.Models;
using GymMangement.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.BLL.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork;
    

        public SessionService(IUnitOfWork unitOfWork  )
        {
            _unitOfWork = unitOfWork;
           
        }

        public async Task<IEnumerable<SessionViewModel>?> GetAllSessionsAsync(CancellationToken ct = default)
        {var SessionRepo = _unitOfWork.SessionRepository;
            var Sessions = await SessionRepo.GetAllSessionsWithTrainerAndCategory(ct);
            if (Sessions == null || !Sessions.Any()) return null;
            var MappedSessions = Sessions.Select(S => new SessionViewModel()
            {
                Id = S.Id,
                Capacity = S.Capacity,
                CategoryName = S.Category.CategoryName,
                TrainerName = S.Trainer.Name,
                Description = S.Description,
                StartDate = S.StartDate,
                EndDate = S.EndDate,
                
            });

            foreach (var session in MappedSessions)
            {
                session.AvailableSlots = session.Capacity - await SessionRepo.GetCountOfBookedSlotsAsync(session.Id, ct);
                // N + 1 Problem : This will result in multiple database calls, one for each session. Consider optimizing this by fetching the booked slots count in a single query if possible.
            };

            return MappedSessions;
        }
    }
}
