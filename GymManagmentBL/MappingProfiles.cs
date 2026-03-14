using AutoMapper;
using GymManagementBLL.View_Models.BookingVms;
using GymManagementSystemBLL.ViewModels.SessionViewModels;
using GymManagmentBLL.ViewModels.BookingViewModels;
using GymManagmentBLL.ViewModels.MemberShipViewModels;
using GymManagmentBLL.ViewModels.MemberViewModels;
using GymManagmentBLL.ViewModels.SessionsViewModels;
using GymManagmentDAL.Entites;

namespace GymManagmentBLL
{
    public class MappingProfiles : Profile
    {
        public MappingProfiles()
        {
            MappingSession();
            MappingMember();
            MappingMambership();
            MappingBooking();
        }
        private void MappingSession()
        {
            CreateMap<Session, SessionViewModel>()
               .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.CategoryName))
               .ForMember(dest => dest.TrainerName, opt => opt.MapFrom(src => src.Trainer.Name))
               .ForMember(dest => dest.AvailableSlots, opt => opt.Ignore());

            CreateMap<CreateSessionViewModel, Session>();
            CreateMap<Session, UpdateSessionViewModel>();
            CreateMap<UpdateSessionViewModel, Session>();


        }
        private void MappingMambership()
        {
            CreateMap<Membership,MemberShipViewModel>()
                .ForMember(dest => dest.MemberName, opt => opt.MapFrom(src => src.Member.Name))
                .ForMember(dest => dest.PlanName, opt => opt.MapFrom(src => src.Plan.Name))
                .ForMember(dest=>dest.StartDate ,opt=>opt.MapFrom(src=>src.CreatedAt));
            CreateMap<CreateMembershipViewModel, Membership>();
            CreateMap<Plan, PlanSelectListViewModel>();
            CreateMap<Member, MemberSelectListViewModel>();
        }
        private void MappingMember()
        {
            CreateMap<CreateMemberViewModel, Member>()
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => src))
                .ForMember(dest => dest.HealthRecord, opt => opt.MapFrom(src => src.HealthRecordViewModel));

            CreateMap<CreateMemberViewModel, Address>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.BuildingNumber))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Street))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City));

            CreateMap<HealthRecordViewModel, HealthRecord>().ReverseMap();
            CreateMap<Member, MemberViewModel>()
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender.ToString()))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src =>
                src.DateOfBirth == DateOnly.MinValue? null: src.DateOfBirth.ToString("yyyy-MM-dd")))
                .ForMember(dest => dest.Address, opt => opt.MapFrom(src => $"{src.Address.BuildingNumber}, {src.Address.Street}, {src.Address.City}")
                );

            CreateMap<Member, MemberToUpdateViewModel>()
                .ForMember(dest => dest.BuildingNumber, opt => opt.MapFrom(src => src.Address.BuildingNumber))
                .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.Address.City))
                .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Address.Street));





        }
        private void MappingBooking()
        {
            CreateMap<MemberSessions, MemberForSessionViewModel>()
                .ForMember(dest =>dest.MemberName ,opt =>opt.MapFrom(src=>src.Member.Name))
                .ForMember(dest => dest.BookingDate, opt => opt.MapFrom(src => src.CreatedAt.ToString()));
            CreateMap<CreateBookingViewModel, MemberSessions>();
        }
    }
}
