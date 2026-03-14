using AutoMapper;
using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels.MemberShipViewModels;
using GymManagmentDAL.Entites;
using GymManagmentDAL.Repositories.Classes;
using GymManagmentDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Services.Classes
{
    public class MemberShipService : IMembershipService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper ;
        public MemberShipService(IUnitOfWork unitOfWork, IMapper mapper)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
        }

        public IEnumerable<MemberShipViewModel> GetAllMemberships()
        {
            var memberships = _unitOfWork.MembershipRepo.GetAllMembershipsWithMemberAndPlanNames(s => s.Status == "Active");
            var MembershipsViewModel = _mapper.Map<IEnumerable<MemberShipViewModel>>(memberships);
            if (MembershipsViewModel == null || !MembershipsViewModel.Any()) return [];

            return MembershipsViewModel;

        }
        public bool CreateMembership(CreateMembershipViewModel createdMembership)
        {
            if (!IsMemberExist(createdMembership.MemberId) || !IsPlanExist(createdMembership.PlanId) || IsMemberHaveActiveMembership(createdMembership.MemberId))
            {
                return false;
            }
            var Membership = _unitOfWork.MembershipRepo;
            var MembershiptoCreate=_mapper.Map<Membership>(createdMembership);
            var Plan = _unitOfWork.GetRepo<Plan>().GetById(createdMembership.PlanId);
            MembershiptoCreate.EndDate = DateTime.Now.AddDays(Plan!.DurationDays);
            Membership.Add(MembershiptoCreate);
            return _unitOfWork.SaveChanges() > 0;


        }
      

        public IEnumerable<PlanSelectListViewModel> GetAllPlanSelectList()
        {
           var plans= _unitOfWork.GetRepo<Plan>().GetAll(p=>p.IsActive);
            var plansSelectListViewModel = _mapper.Map<IEnumerable<PlanSelectListViewModel>>(plans);
            if (plansSelectListViewModel == null || !plansSelectListViewModel.Any()) return [];
            return plansSelectListViewModel;
        }

        public IEnumerable<MemberSelectListViewModel> GetAllMemberSelectList()
        {
            var members = _unitOfWork.GetRepo<Member>().GetAll();
            var membersSelectListViewModel = _mapper.Map<IEnumerable<MemberSelectListViewModel>>(members);
            if (membersSelectListViewModel == null || !membersSelectListViewModel.Any()) return [];
            return membersSelectListViewModel;
        }
        public bool CancelMembership(int MembershipId)
        {
            var membership = _unitOfWork.MembershipRepo;
            var MembershipToDelete = membership.GetMembershipToDelete(m=>m.MemberId==MembershipId&& m.Status.ToLower() == "active");
            if (MembershipToDelete == null  ) return false;
           _unitOfWork.MembershipRepo.Delete(MembershipToDelete);
            return _unitOfWork.SaveChanges() > 0;
        }

        #region Helper Methods

        private bool IsMemberExist(int id) => _unitOfWork.GetRepo<Member>().GetById(id) != null;
        private bool IsPlanExist(int id) => _unitOfWork.GetRepo<Plan>().GetById(id) != null;

        private bool IsMemberHaveActiveMembership(int memberId) => _unitOfWork.MembershipRepo.GetAllMembershipsWithMemberAndPlanNames(s => s.MemberId == memberId && s.Status == "Active").Any();

      


        #endregion
    }
}
