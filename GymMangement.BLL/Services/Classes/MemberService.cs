using AutoMapper;
using GymMangement.BLL.Services.Attachment;
using GymMangement.BLL.ViewModels.MemberViewModels;
using GymMangement.DAL.Data.Models;
using GymMangement.DAL.Repositories.Interfaces;
using GymMangement.PL.Services.Interfaces;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.BLL.Services.Classes
{
    public class MemberService : IMemberService
    {
       
        private readonly IUnitOfWork unitOfWork;
        private readonly IMapper _mapper;
        private readonly IAttachmentService _attachmentService;

        public MemberService(IUnitOfWork unitOfWork , IMapper mapper ,IAttachmentService attachmentService)
        {
            this.unitOfWork = unitOfWork;
            _mapper = mapper;
            _attachmentService = attachmentService;
        }

        public async Task<bool> CreateMemberAsync(CreateMemberViewModel model, CancellationToken ct = default)
        {
            // Check Email is Exist 
            var EmailExist = await unitOfWork.GetRepository<Member>().AnyAsync(m => m.Email == model.Email, ct);
            // Check Phone is Exist
            var PhoneExist = await unitOfWork.GetRepository<Member>().AnyAsync(m => m.Phone == model.Phone, ct);
            // Email Or Phone  Exist return false

            if (EmailExist || PhoneExist) return false;

            //  Else Return true  and  Add  member


            // Upload Photo 

         var StoredPhotoName = await _attachmentService.UploadAsync(model.PhotoFile.OpenReadStream(), model.PhotoFile.FileName, "MembersPhoto", ct);
            if (string.IsNullOrWhiteSpace(StoredPhotoName)) return false; 
            var member = _mapper.Map<CreateMemberViewModel, Member>(model);
            member.Photo = StoredPhotoName; 
            unitOfWork.GetRepository<Member>().Add(member); // Local 
           var Result = await unitOfWork.SaveChangesAsync(ct); // Save Changes To DB
            if(Result > 0)
            {
                return true;
            }
            else
            {
                // Delete Uploaded Photo
                _attachmentService.Delete(StoredPhotoName, "MembersPthot"); 
                return false; 
            }
        }

        public async Task<HealthRecordViewModel?> GetMemberHealthRecordAsync(int MemberId, CancellationToken ct = default)
        {
            var record = await unitOfWork.GetRepository<HealthRecord>().FirstOrDefaultAsync(x => x.MemberId == MemberId, ct: ct);

            if (record == null) return null;
            else
                return _mapper.Map<HealthRecord, HealthRecordViewModel>(record);


        }

        public async Task<MemberViewModel?> GetMemberDetailsByIdAsync(int MemberId, CancellationToken ct = default)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(MemberId, ct);
            if (member == null) return null;

            var model = _mapper.Map<Member, MemberViewModel>(member); 


            var ActiveMembership = await unitOfWork.GetRepository<MemberShip>().FirstOrDefaultAsync(x => x.MemberId == MemberId && x.EndDate > DateTime.Now);

            if (ActiveMembership is not null)
            {
                var ActivePlan = await unitOfWork.GetRepository<Plan>().GetByIdAsync(ActiveMembership.PlanId, ct);
                model.PlanName = ActivePlan?.Name;

                model.MembershipStartDate = ActiveMembership.CreatedAt.ToString();
                model.MembershipEndDate = ActiveMembership.EndDate.ToString();
            }
            return model;

        }

        async Task<IEnumerable<MemberViewModel>> IMemberService.GetAllMembersAsync(CancellationToken ct)
        {

            var members = await unitOfWork.GetRepository<Member>().GetAllAsync(ct: ct);
            if (!members.Any()) return [];


            var memberViewModel = _mapper.Map<IEnumerable<Member>, IEnumerable<MemberViewModel>>(members);
           
            return memberViewModel;


        }

        public async Task<MemberToUpdateViewModel?> GetMemberToUpdateByIdAsync(int MemberId, CancellationToken ct = default)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(MemberId, ct);
            if (member == null) return null;
            else
                return _mapper.Map<Member, MemberToUpdateViewModel>(member);
        }

        public async Task<bool> UpdateMemberDetailsAsync(int Id, MemberToUpdateViewModel model, CancellationToken ct = default)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(Id, ct);
            if (member == null) return false;
            // Check Email And Phone If Exist ?
            var EmailExists = await unitOfWork.GetRepository<Member>().AnyAsync(x => x.Email == model.Email && x.Id != Id);
            var PhoneExists = await unitOfWork.GetRepository<Member>().AnyAsync(x => x.Phone == model.Phone && x.Id != Id);

            if (EmailExists || PhoneExists) return false;
            
            _mapper.Map<MemberToUpdateViewModel, Member>(model, member);


            member.UpdatedAt = DateTime.Now;

            unitOfWork.GetRepository<Member>().Update(member);
            var Result = await unitOfWork.SaveChangesAsync(ct);
            return Result > 0;

        }

        public async Task<bool> RemoveMemberAsync(int memberId, CancellationToken ct)
        {
            var member = await unitOfWork.GetRepository<Member>().GetByIdAsync(memberId, ct);
            if (member == null) return false;
                                                                                                // Problem In future We Will Handel : أن شاء الله 
            var HasFutureSession = await unitOfWork.GetRepository<Booking>().AnyAsync(b => b.MemberId == memberId && b.Session.StartDate > DateTime.Now ,ct);
            if (HasFutureSession) return false;

           
            unitOfWork.GetRepository<Member>().Delete(member ); // Delete  Local
            var Result = await unitOfWork.SaveChangesAsync(ct); // Save Changes To DB
            return Result > 0;



        }

        
    }
}
