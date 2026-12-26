using AutoMapper;
using GymMangement.BLL.Common;
using GymMangement.BLL.Services.Interfaces;
using GymMangement.BLL.ViewModels.MembershipViewModels;
using GymMangement.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.BLL.Services.Classes
{
    public class MembershipService : IMembershipService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;

        public MembershipService(IUnitOfWork unitOfWork , IMapper mapper)
                {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }


        public async Task<IEnumerable<MembershipViewModel>> GetAllMembershipsAsync(CancellationToken ct = default)
        {
            var Memberships = await _unitOfWork.MembershipRepository.GetMemberShipsWithMembersAndPlans(m => m.EndDate > DateTime.Now , ct);
            return _mapper.Map<IEnumerable<MembershipViewModel>>(Memberships); 
        }

        public async Task<Result> CreateMembershipAsync(CreateMembershipViewModel model, CancellationToken ct = default)
        {
            // Check if Member Is Exist 
            var MemberExist = await _unitOfWork.GetRepository<Member>().AnyAsync(m => m.Id == model.MemberId, ct);
            if (!MemberExist) return Result.NotFound("Member Is Not Found "); 

            // Check If Plan Is Exist 
            var PlanExist = await _unitOfWork.GetRepository<Plan>().AnyAsync(P => P.Id == model.PlanId, ct);
            if (!PlanExist) return Result.NotFound("Plan Is Not Found ");

            // Check Membership Has Active MEmberShip or Not  
            var hasActiveMembership =await _unitOfWork.MembershipRepository.AnyAsync(m => m.MemberId == model.MemberId &&  m.EndDate > DateTime.Now, ct);
            if (hasActiveMembership) return Result.Fail("Member already has an active membership.");

            // Check Active Plan 
            var ActivePlan = await _unitOfWork.GetRepository<Plan>().GetByIdAsync(model.PlanId, ct);
            if (ActivePlan == null) return Result.NotFound("Plan Not Found "); 

            if (!ActivePlan.IsActive) return Result.Fail(" Plan Is Not Active ");

            //var Membership = new MemberShip
            //{
            //    MemberId = model.MemberId,
            //    PlanId = model.PlanId,
            //    CreatedAt = DateTime.Now,
            //    EndDate = (model.StartDate ?? DateTime.Now).AddDays(ActivePlan.DurationDays)
            //};

            var MembershipMaped = _mapper.Map<MemberShip>(model);
            MembershipMaped.EndDate = (model.StartDate ?? DateTime.Now).AddDays(ActivePlan.DurationDays);

            _unitOfWork.MembershipRepository.Add(MembershipMaped);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed To Create New Membership");   

        }

        public async Task<IEnumerable<MemberSelectListViewModel>> GetMembersForDropDownAsync(CancellationToken ct = default)
        {
            var members = await _unitOfWork.GetRepository<Member>().GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
        }
        public async Task<IEnumerable<PlanSelectListViewModel>> GetPlansForDropDownAsync(CancellationToken ct = default)
        {
            var Plans = await _unitOfWork.GetRepository<Plan>().GetAllAsync();
            return _mapper.Map<IEnumerable<PlanSelectListViewModel>>(Plans); 
        }
        public async Task<Result> DeleteActiveMembershipAsync(int memberId, CancellationToken ct = default)
        {
            var ActiveMembership =await _unitOfWork.MembershipRepository.FirstOrDefaultAsync(m => m.MemberId == memberId && m.EndDate > DateTime.Now ,true , ct );
            if (ActiveMembership is null) return Result.Fail("Active Membership Is Not Found for The Member", ResultKind.NotFound);

            _unitOfWork.MembershipRepository.Delete(ActiveMembership);
            var result = await _unitOfWork.SaveChangesAsync(ct);
            return result > 0 ? Result.Ok() : Result.Fail("Failed To Delete Active  Membership  ");
        }
    }
}
