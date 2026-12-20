using GymMangement.BLL.Services.Interfaces;
using GymMangement.BLL.ViewModels.AnalyticsViewModels;
using GymMangement.DAL.Data.Models;
using GymMangement.DAL.Repositories.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.BLL.Services.Classes
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IUnitOfWork _unitOfWork;

        public AnalyticsService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }


        public async Task<AnalyticsViewModel> GetDataAsync(CancellationToken ct = default)
        {
            var Now = DateTime.Now;
            var UpcomingSessions = await _unitOfWork.SessionRepository.CountAsync(s => s.StartDate > Now, ct);
            var OngoingSessions = await _unitOfWork.SessionRepository.CountAsync(s => s.StartDate <= Now && s.EndDate >= Now, ct);
            var CompletedSessions = await _unitOfWork.SessionRepository.CountAsync(s => s.EndDate < Now, ct);
            var TotalMembers = await _unitOfWork.GetRepository<Member>().CountAsync(ct:ct);
            var TotalTrainers = await _unitOfWork.GetRepository<Trainer>().CountAsync(ct: ct);
            var ActiveMemebrs = await _unitOfWork.GetRepository<MemberShip>().CountAsync(X=>X.EndDate > Now,ct);
            return new AnalyticsViewModel()
            {
                TotalMembers = TotalMembers,
                ActiveMembers = ActiveMemebrs,
                TotalTrainers = TotalTrainers,
                UpcomingSessions = UpcomingSessions,
                OngoingSessions = OngoingSessions,
                CompletedSessions = CompletedSessions
            };


        }
    }
}
