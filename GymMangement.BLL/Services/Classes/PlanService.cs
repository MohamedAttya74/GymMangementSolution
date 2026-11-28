using GymMangement.BLL.Services.Interfaces;
using GymMangement.BLL.ViewModels.PlanViewModels;
using GymMangement.DAL.Data.Models;
using GymMangement.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.BLL.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IGenericRepository<Plan> _planRepository;
        private readonly IGenericRepository<MemberShip> _membershipRepository;

        public PlanService(IGenericRepository<Plan> planRepository , IGenericRepository<MemberShip> membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }
        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct)
        {
            var Plans = await _planRepository.GetAllAsync(ct: ct);
            if (!Plans.Any()) return [];

            var model = Plans.Select(P => new PlanViewModel()
            {
                Id = P.Id,
                Name = P.Name,
                Description = P.Description,
                Price = P.Price,
                DurationDays = P.DurationDays,
                IsActive = P.IsActive
            });
            return model;
        }

        public async Task<PlanViewModel?> GetPlanByIdAsync(int planId, CancellationToken ct = default)
        {
            var Plan = await _planRepository.GetByIdAsync(planId, ct);
            if (Plan is null) return null;
            else
                return new PlanViewModel()
                {
                    Name = Plan.Name,
                    Description = Plan.Description,
                    Price = Plan.Price,
                    DurationDays = Plan.DurationDays,
                    IsActive = Plan.IsActive
                };
        }

        public async Task<UpdatePlanViewModel?> GetPlanToUpdateAsync(int planId, CancellationToken ct = default)
        {
            var Plan = await _planRepository.GetByIdAsync(planId, ct);
            if (Plan is null || !Plan.IsActive) return null;
            if (await HasActiveMembershipsAsync(planId, ct)) return null;
            else
                return new UpdatePlanViewModel()
                {
                    PlanName = Plan.Name,
                    Description = Plan.Description,
                    Price = Plan.Price,
                    DurationDays = Plan.DurationDays
                };
        }

        public async Task<bool> ToggleActivationِAsync(int planId, CancellationToken ct = default)
        {
            var Plan = await _planRepository.GetByIdAsync(planId, ct);
            if (Plan is null) return false;
            if (Plan.IsActive && await HasActiveMembershipsAsync(planId, ct)) return false;

            Plan.IsActive = !Plan.IsActive;
            Plan.UpdatedAt = DateTime.Now;
              var Result =   await  _planRepository.UpdateAsync(Plan, ct);
            return Result > 0; 
        }

        public async Task<bool> UpdateToPlanAsync(int planId, UpdatePlanViewModel model, CancellationToken ct = default)
        {
            var Plan = await _planRepository.GetByIdAsync(planId, ct);
            if (Plan is null) return false;
           
            if (await HasActiveMembershipsAsync(planId, ct)) 
                    return false;
           
            Plan.DurationDays = model.DurationDays;
            Plan.Description = model.Description;
            Plan.Price = model.Price;
            Plan.UpdatedAt = DateTime.Now;
            var Result =   await _planRepository.UpdateAsync(Plan, ct);
            return Result > 0; 




        }




        #region Helper Methods

        private async Task<bool> HasActiveMembershipsAsync( int planId  , CancellationToken ct)
        {
            return await _membershipRepository.AnyAsync(m =>m.PlanId == planId && m.EndDate > DateTime.Now, ct);
        }

        #endregion

    }
}
