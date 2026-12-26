using AutoMapper;
using GymMangement.BLL.Common;
using GymMangement.BLL.Services.Interfaces;
using GymMangement.BLL.ViewModels.SessionsViewModels;
using GymMangement.DAL.Data.Models;
using GymMangement.DAL.Data.Models.Enums;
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
        private readonly IMapper _mapper;

        public SessionService(IUnitOfWork unitOfWork , IMapper mapper  )
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public async Task<Result> CreateSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if(model.EndDate <= model.StartDate) return Result.Validation("EndDate Must be After StartDate ") ; // End date must be after start date
            if(model.StartDate < DateTime.Now) return Result.Validation(" Start date must be in the future"); // Start date must be in the future
            if(model.Capacity < 1 || model.Capacity > 25) return Result.Validation(" Capacity must be between 1 and 25"); // Capacity must be between 1 and 25
            
            var Trainer  = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId);
            if(Trainer == null) return Result.NotFound("Trainer not found"); // Trainer must exist

            var Category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(model.CategoryId);
            if (Category == null) return Result.NotFound("Category not found"); // Category must exist

            var IsValid = Enum.TryParse<Specialties>(Category.CategoryName , true , out var CategorySpecialty);
            if(!IsValid || Trainer.Specialty != CategorySpecialty ) return Result.Validation("Invalid category for this trainer"); // Category name must be a valid Specialty
            
            var Session = _mapper.Map<CreateSessionViewModel, Session>(model);

            _unitOfWork.GetRepository<Session>().Add(Session); // Locally
            var Resultt =  await _unitOfWork.SaveChangesAsync(ct);
            return Resultt > 0  ? Result.Ok() : Result.Fail("Failed to create session");
        }
        public async Task<IEnumerable<SessionViewModel>?> GetAllSessionsAsync(CancellationToken ct = default)
        {var SessionRepo = _unitOfWork.SessionRepository;
            var Sessions = await SessionRepo.GetAllSessionsWithTrainerAndCategory(ct:ct);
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

        public async Task<IEnumerable<CategorySelectViewModel>> GetCategoriesForDropDownAsync(CancellationToken ct = default)
        {
            var Result = await _unitOfWork.GetRepository<Category>().GetAllAsync(ct:ct);
            return _mapper.Map<IEnumerable<Category>,IEnumerable<CategorySelectViewModel>>(Result);
        }

        public async Task<Result<SessionViewModel>> GetSessionByIdAsync(int id, CancellationToken ct = default)
        {
          var Session =await _unitOfWork.SessionRepository.GetSessionWithTrainerAndCategoryByIdAsync(id, ct);
            if (Session == null)
                return Result<SessionViewModel>.NotFound("Session not found");
            else
            {
              var MappedSession =   _mapper.Map<Session, SessionViewModel>(Session);
                MappedSession.AvailableSlots = MappedSession.Capacity - await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(id, ct);
              return Result<SessionViewModel>.Ok(MappedSession);
            }
        }

        public async Task<IEnumerable<TrainerSelectViewModel>> GetTrainersForDropDownAsync(CancellationToken ct = default)
        {
            var Result = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct: ct);
            return _mapper.Map<IEnumerable<Trainer>, IEnumerable<TrainerSelectViewModel>>(Result);
        }
        public async Task<Result<UpdateSessionViewModel>> GetSessionToUpdateAsync(int id, CancellationToken ct = default)
        {
            var Session = await _unitOfWork.SessionRepository.GetByIdAsync(id, ct);
            if(Session == null ) return Result<UpdateSessionViewModel>.NotFound("Session not found");

            if (Session.StartDate <= DateTime.Now) return Result<UpdateSessionViewModel>.Validation("Cannot update a session that has already started Or Completed  ");
            var BookingCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(id, ct);
            if(BookingCount > 0) return Result<UpdateSessionViewModel>.Validation("Cannot update a session that has already been booked");

            var MappedSession = _mapper.Map<Session, UpdateSessionViewModel>(Session);

            return Result<UpdateSessionViewModel>.Ok(MappedSession);
        }


        public async Task<Result> UpdateSessionAsync(int Id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var Session = await _unitOfWork.SessionRepository.GetByIdAsync(Id, ct);
            if (Session == null) return Result.NotFound("Session not found");

            if (Session.StartDate <= DateTime.Now) return Result.Validation("Cannot update a session that has already started  ");
            if(model.EndDate <= model.StartDate) return Result.Validation("EndDate Must be After StartDate "); // End date must be after start date)
            if(model.StartDate < DateTime.Now) return Result.Validation(" Start date must be in the future"); // Start date must be in the future)

            var BookingCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(Id, ct);
            if (BookingCount > 0) return Result.Validation("Cannot update a session that has already been booked");

            var Trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(model.TrainerId);
            if (Trainer == null) return Result.NotFound("Trainer not found"); // Trainer must exist

            var Category = await _unitOfWork.GetRepository<Category>().GetByIdAsync(Session.CategoryId);
            if (Category == null) return Result.NotFound("Category not found"); // Category must exist

            var IsValid = Enum.TryParse<Specialties>(Category?.CategoryName, true, out var CategorySpecialty);
            if (!IsValid || Trainer.Specialty != CategorySpecialty) return Result.Fail("Invalid category for this trainer"); // Category name must be a valid Specialty

            _mapper.Map<UpdateSessionViewModel, Session>(model, Session);
             Session.UpdatedAt = DateTime.Now;
           
            _unitOfWork.SessionRepository.Update(Session); // Locally
            var Resultt = await _unitOfWork.SaveChangesAsync(ct);
            return Resultt > 0 ? Result.Ok() : Result.Fail("Failed to update session");
        }

        public async Task<Result> RemoveSessionAsync(int Id, CancellationToken ct = default)
        {
            var Session = await _unitOfWork.SessionRepository.GetByIdAsync(Id, ct);
            if (Session == null) return Result.NotFound("Session not found");
            
            if (Session.EndDate >= DateTime.Now) return Result.Validation("Cannot delete a session that has not ended yet");

            var BookingCount = await _unitOfWork.SessionRepository.GetCountOfBookedSlotsAsync(Id, ct);
            if(BookingCount > 0) return Result.Validation("Cannot delete a session that has already been booked");

            _unitOfWork.SessionRepository.Delete(Session); // Locally

            var Resultt = await _unitOfWork.SaveChangesAsync(ct);
            return Resultt > 0 ? Result.Ok() : Result.Fail("Failed to delete session");

        }
    }
}
