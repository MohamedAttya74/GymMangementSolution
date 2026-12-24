using AutoMapper;
using GymMangement.BLL.ViewModels.MembershipViewModels;
using GymMangement.BLL.ViewModels.MemberViewModels;
using GymMangement.BLL.ViewModels.SessionsViewModels;
using GymMangement.DAL.Data.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymMangement.BLL
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            MapMember();
            MapSession();
            MapMembership();
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>()
              .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.street} - {src.Address.City}"))
              .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
              .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()));

            CreateMap<HealthRecord, HealthRecordViewModel>().ReverseMap();

            CreateMap<Member, MemberToUpdateViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

            CreateMap<MemberToUpdateViewModel, Member>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.Photo, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.street = src.Street;
                    dest.Address.City = src.City;
                });
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
                {
                    BuildingNumber = src.BuildingNumber,
                    street = src.Street,
                    City = src.City
                }))
                .ForMember(dest => dest.HealthRecord, opt => opt.MapFrom(src => src.HealthRecordViewModel));

        }

        private void MapSession()
        {
           CreateMap<CreateSessionViewModel , Session>();

            CreateMap <Category, CategorySelectViewModel>();
            CreateMap <Trainer, TrainerSelectViewModel>();
            CreateMap<Session, SessionViewModel>()
                .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
                .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name));
            CreateMap<Session, UpdateSessionViewModel>().ReverseMap();
               
        }
        private void  MapMembership()
        {
            CreateMap<MemberShip, MembershipViewModel>()
                .ForMember(des => des.MemberName, option => option.MapFrom(src => src.Member.Name))
                .ForMember(des => des.PlanName, option => option.MapFrom(src => src.Plan.Name))
                .ForMember(des=> des.StartDate , option=>option.MapFrom(src =>src.CreatedAt));

            CreateMap<MembershipViewModel, MemberShip>(); 
            CreateMap<Member, MemberSelectListViewModel>(); 
            CreateMap<Plan, PlanSelectListViewModel>();
            CreateMap<CreateMembershipViewModel, MemberShip>(); 

        }
    }
}
