using GymManagmentBLL.ViewModels.MemberShipViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Services.Interfaces
{
    public interface IMembershipService
    {
        IEnumerable<MemberShipViewModel> GetAllMemberships();
        IEnumerable<PlanSelectListViewModel> GetAllPlanSelectList();
        IEnumerable<MemberSelectListViewModel> GetAllMemberSelectList();
       
        bool CreateMembership(CreateMembershipViewModel createdMembership);
        bool CancelMembership(int MembershipId);
    }
}
