using AutoMapper;
using Gym_Management_project.Entities;
using Gym_Management_project.Entities.Enums;
using Gym_Management_project.ViewModels.MemberViewModels;
using Gym_Management_project.ViewModels.PlanViewModels;
using Gym_Management_project.ViewModels.TrainerViewModel;
using Gym_Management_project.ViewModels.TrainerViewModels;

namespace Gym_Management_project.Profiles
{
    public class MappingProfile:Profile
    {
        public MappingProfile()
        {
            MapMember();
            #region plan
            CreateMap<Plan, PlanViewModel>();

            CreateMap<Plan, UpdatePlanViewModel>();

            CreateMap<UpdatePlanViewModel, Plan>()
                .ForMember(dest => dest.Name, opt => opt.Ignore());
            #endregion
            MapTrainer();
        }

        private void MapTrainer()
        {
            CreateMap<Trainer, TrainerViewModel>()
                .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.Specialties,
                opt => opt.MapFrom(src => src.Specialties == Specialties.GeneralFitness ? "General Fitness" : src.Specialties.ToString()));
            CreateMap<Trainer, TrainerDetailsViewModel>()
                .ForMember(dest => dest.Specialties,
                opt => opt.MapFrom(src => src.Specialties == Specialties.GeneralFitness ? "General Fitness" : src.Specialties.ToString()))
                .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.HireDate, opt => opt.MapFrom(src => src.HireDate.ToString("d MMM yyyy")));
            CreateMap<CreateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));
            CreateMap<Trainer, UpdateTrainerViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));
            CreateMap<UpdateTrainerViewModel, Trainer>()
                .ForMember(dest => dest.Name, opt => opt.Ignore())
                .ForMember(dest => dest.Address, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                });
        }

        private void MapMember()
        {
            CreateMap<Member, MemberViewModel>();
            CreateMap<Member, MemberDetailsVieewModel>()
                .ForMember(dest => dest.Address,
                opt => opt.MapFrom(src => $"{src.Address.BuildingNumber} - {src.Address.Street} - {src.Address.City}"))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DateOfBirth.ToShortDateString()))
                .ForMember(dest => dest.PlanName,
                opt => opt.MapFrom(src => src.MemberShips.Select(m => m.Plan.Name).FirstOrDefault()))
                .ForMember(dest => dest.MembershipStartDate
                , opt => opt.MapFrom(src => src.MemberShips.Any() ? src.MemberShips.First().StartDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipEndDate
                , opt => opt.MapFrom(src => src.MemberShips.Any() ? src.MemberShips.First().EndDate.ToShortDateString() : null))
                .ForMember(dest => dest.MembershipStatus,
                opt => opt.MapFrom(src => src.MemberShips.Any() ? src.MemberShips.First().status : null));
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => new Address()
                {
                    BuildingNumber = src.BuildingNumber,
                    Street = src.Street,
                    City = src.City
                }));
            CreateMap<Member, UpdateMemberViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City));

            //CreateMap<UpdateMemberViewModel, Member>()
            //    .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src));
            CreateMap<UpdateMemberViewModel, Member>()
                .AfterMap((src, dest) =>
                {
                    dest.Address.BuildingNumber = src.BuildingNumber;
                    dest.Address.Street = src.Street;
                    dest.Address.City = src.City;
                    //dest.UpdatedAt = DateTime.UtcNow;
                });


        }
    }
}
