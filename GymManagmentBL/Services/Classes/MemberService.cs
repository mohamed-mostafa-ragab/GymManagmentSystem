using AutoMapper;
using GymManagmentBLL.Services.AttachmentServices;
using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels.MemberViewModels;
using GymManagmentDAL.Entites;
using GymManagmentDAL.Repositories.Interfaces;
namespace GymManagmentBLL.Services.Classes
{
    public class MemberService(IUnitOfWork unitOfWork, IMapper mapper, IAttachmentService attachmentService) : IMemberService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;
        private readonly IAttachmentService _attachmentService = attachmentService;

        public bool CreateMember(CreateMemberViewModel createdMember)
        {
            try
            {
                if ( IsPhoneExists(createdMember.Phone)||IsEmailExists(createdMember.Email) ) return false;

                var PhotoName = _attachmentService.Upload("Members",createdMember.PhotoFile);
                if (string.IsNullOrEmpty(PhotoName) ) return false;
                var member =_mapper.Map<Member>(createdMember);
                member.photo=PhotoName; 
                _unitOfWork.GetRepo<Member>().Add(member) ;
                var IsCreated= _unitOfWork.SaveChanges()>0;
                if (!IsCreated) {
                    _attachmentService.Delete("Members", PhotoName);
                    return false;
                }
                else
                return IsCreated;

            }
            catch(Exception)
            {
                return false;
            }

        }
        public IEnumerable<MemberViewModel> GetAllMembers()
        {
            var Members = _unitOfWork.GetRepo<Member>().GetAll();
            if (Members is null || !Members.Any()) return [];
            var MemberViewModels =_mapper.Map<IEnumerable<MemberViewModel>>(Members);
            return MemberViewModels;
        }

        public MemberViewModel? GetMemberDetails(int MemberId)
        {
            var Mebmer = _unitOfWork.GetRepo<Member>().GetById(MemberId);
            if (Mebmer is null) return null;
            var ViewModel = _mapper.Map<MemberViewModel>(Mebmer);
            var ActiveMembership = _unitOfWork.GetRepo<Membership>().GetAll(m => m.MemberId == MemberId && 
             m.Status =="Active").FirstOrDefault();
            if (ActiveMembership != null)
            {
                var plan = _unitOfWork.GetRepo<Plan>().GetById(ActiveMembership.PlanId);
                ViewModel.MemberShipStartDate = ActiveMembership.CreatedAt.ToString("yyyy-MM-dd");
                ViewModel.MemberShipEndDate = ActiveMembership.EndDate.ToString("yyyy-MM-dd");
                ViewModel.PlanName = plan?.Name;
            }
            return ViewModel;
        }

        public HealthRecordViewModel? GetHealthRecordDetails(int MemberId)
        {
            var MemberHealthRecord= _unitOfWork.GetRepo<HealthRecord>().GetById(MemberId);
            if (MemberHealthRecord is null) return null;
            var HealthRecordViewModel = _mapper.Map<HealthRecordViewModel>(MemberHealthRecord);
            return HealthRecordViewModel;
        }

        public MemberToUpdateViewModel? GetMemberToUpdate(int MemberId)
        {
            var member = _unitOfWork.GetRepo<Member>().GetById(MemberId);

            if (member is null) return null;
            return _mapper.Map<MemberToUpdateViewModel>(member);
        }

        public bool UpdateMember(int Id, MemberToUpdateViewModel memberToUpdate)
        {
            try
            {
                if ( IsEmailExists(memberToUpdate.Email, Id) ||IsPhoneExists(memberToUpdate.Phone, Id))
                    return false;

                var Repo = _unitOfWork.GetRepo<Member>();
                var Member =Repo.GetById(Id);
                if (Member is null) return false;

               
                #region Map
                Member.Name = memberToUpdate.Name;
                Member.Email = memberToUpdate.Email;
                Member.Phone = memberToUpdate.Phone;
                Member.photo = memberToUpdate.Photo!;
                Member.Address.BuildingNumber = memberToUpdate.BuildingNumber;
                Member.Address.Street = memberToUpdate.Street;
                Member.Address.City = memberToUpdate.City;
                Member.UpdatedAt = DateTime.Now; 
                #endregion

                _unitOfWork.GetRepo<Member>().Update(Member);
                return _unitOfWork.SaveChanges() > 0;

            }
            catch 
            {
                return false;
            }


        }
        public bool RemoveMember(int MemberId)
        {
            try
            {
                var Member = _unitOfWork.GetRepo<Member>().GetById(MemberId);
                if (Member is null) return false;
                var SessionsIds = _unitOfWork.GetRepo<MemberSessions>().GetAll(ms => ms.MemberId == MemberId)
                    .Select(x=>x.SessionId);
                var HasFutureSessions = _unitOfWork.GetRepo<Session>().GetAll(
                    x => SessionsIds.Contains(x.Id) && x.StartDate > DateTime.Now).Any();
                if (HasFutureSessions) return false;
                var MemberMemberships = _unitOfWork.GetRepo<MemberSessions>().GetAll(m => m.MemberId == MemberId);
                if (MemberMemberships is not null && MemberMemberships.Any() )
                foreach (var membership in MemberMemberships)
                {
                        _unitOfWork.GetRepo<MemberSessions>().Delete(membership);
                }
                 _unitOfWork.GetRepo<Member>().Delete(Member) ;
                var IsRemoved= _unitOfWork.SaveChanges() > 0;
                if(IsRemoved){
                    _attachmentService.Delete("Members", Member.photo);
                    return true;
                }
                else return false;
            }
            catch
            {
                return false;
            }
        }
        private bool IsEmailExists(string Email)
        {
            if (string.IsNullOrEmpty(Email)) return false;
            return _unitOfWork.GetRepo<Member>().GetAll(m => m.Email == Email).Any();
        }
        private bool IsPhoneExists(string Phone)
        {
            if (string.IsNullOrEmpty(Phone)) return false;
            return _unitOfWork.GetRepo<Member>().GetAll(m => m.Phone == Phone).Any();
        }
        private bool IsEmailExists(string email, int currentId)
        {
            return _unitOfWork.GetRepo<Member>()
                .GetAll(m => m.Email == email && m.Id != currentId)
                .Any();
        }

        private bool IsPhoneExists(string phone, int currentId)
        {
            return _unitOfWork.GetRepo<Member>()
                .GetAll(m => m.Phone == phone && m.Id != currentId)
                .Any();
        }


    }

    
   
}
