using GymMangement.BLL.Services.Interfaces;
using GymMangement.BLL.ViewModels.TrainerViewModels;
using GymMangement.DAL.Data.Models;
using GymMangement.DAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.BLL.Services.Classes
{
    public class TrainerService : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public TrainerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default)
        {

            var trainer = await _unitOfWork.GetRepository<Trainer>().GetAllAsync(ct: ct);
            if (!trainer.Any()) return [];

            return trainer.Select(T => new TrainerViewModel()
            {
                Id = T.Id,
                Name = T.Name,
                Email = T.Email,
                Phone = T.Phone,
                Specialties = T.Specialty.ToString(),
            });


        }
        public async Task<TrainerViewModel?> GetTrainerDetailsAsync(int trainerId, CancellationToken ct = default)
        {
            var Trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, ct);
            if (Trainer is null) return null;

            return new TrainerViewModel()
            {
                Name = Trainer.Name,
                Email = Trainer.Email,
                Phone = Trainer.Phone,
                Specialties = Trainer.Specialty.ToString(),
                DateOfBirth = Trainer.DateOfBirth.ToString(),
                Address = $"{Trainer.Address.BuildingNumber} -  {Trainer.Address.street} - {Trainer.Address.City} ",
            };
        }
        public async Task<bool> CreateTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default)
        {
            var EmailExist = await _unitOfWork.GetRepository<Trainer>().AnyAsync(T => T.Email == model.Email, ct);

            var PhoneExist = await _unitOfWork.GetRepository<Trainer>().AnyAsync(T => T.Phone == model.Phone, ct);

            if (EmailExist || PhoneExist) return false;

            var Trainer = new Trainer()
            {
                Name = model.Name,
                Phone = model.Phone,
                Email = model.Email,
                Gender = model.Gender,
                DateOfBirth = model.DateOfBirth,
                Specialty = model.Specialties,
                Address = new Address
                {
                    City = model.City,
                    street = model.Street,
                    BuildingNumber = model.BuildingNumber
                }
            };
            _unitOfWork.GetRepository<Trainer>().Add(Trainer);
            var Result = await _unitOfWork.SaveChangesAsync(ct);
            return Result > 0;
        }
        public async Task<TrainerToUpdateViewModel?> GetTrainerToUpdateAsync(int trainerId, CancellationToken ct = default)
        {
            var Trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, ct);
            if (Trainer is null) return null;
            return new TrainerToUpdateViewModel()
            {
                Name = Trainer.Name,
                Phone = Trainer.Phone,
                Email = Trainer.Email,
                Specialties = Trainer.Specialty,
                BuildingNumber = Trainer.Address.BuildingNumber,
                Street = Trainer.Address.street,
                City = Trainer.Address.City,
            };
        }
        public async Task<bool> UpdateTrainerDetailsAsync(int trainerId, TrainerToUpdateViewModel model, CancellationToken ct = default)
        {
            var Trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, ct);
            if (Trainer is null) return false;

            var EmailExist = await _unitOfWork.GetRepository<Trainer>().AnyAsync(T => T.Email == model.Email && T.Id != trainerId, ct);
            var PhoneExist = await _unitOfWork.GetRepository<Trainer>().AnyAsync(T => T.Phone == model.Phone && T.Id != trainerId, ct);

            if (PhoneExist || EmailExist) return false;

            Trainer.Email = model.Email;
            Trainer.Phone = model.Phone;
            Trainer.Specialty = model.Specialties;
            Trainer.Address.BuildingNumber = model.BuildingNumber;
            Trainer.Address.street = model.Street;
            Trainer.Address.City = model.City;
            Trainer.UpdatedAt = DateTime.Now;

            _unitOfWork.GetRepository<Trainer>().Update(Trainer);
            var Result = await _unitOfWork.SaveChangesAsync(ct);
            return Result > 0;

        }
        public async Task<bool> RemoveTrainerAsync(int trainerId, CancellationToken ct = default)
        {
            var Trainer = await _unitOfWork.GetRepository<Trainer>().GetByIdAsync(trainerId, ct);
            if (Trainer is null) return false;

            var HasFutureSession = await _unitOfWork.GetRepository<Session>().AnyAsync(S => S.TrainerId == trainerId && S.StartDate > DateTime.Now, ct);
            if (HasFutureSession) return false;

            _unitOfWork.GetRepository<Trainer>().Delete(Trainer);
            var Result = await _unitOfWork.SaveChangesAsync(ct);
            return Result > 0;
        }
    }
}
