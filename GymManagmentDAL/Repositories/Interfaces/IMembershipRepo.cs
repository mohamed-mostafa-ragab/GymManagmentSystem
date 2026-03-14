using GymManagmentDAL.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repositories.Interfaces
{
    public interface IMembershipRepo : IGenericRepo<Membership>
    {
        IEnumerable<Membership> GetAllMembershipsWithMemberAndPlanNames(Func<Membership,bool>?filter =null);
        Membership GetMembershipToDelete( Func<Membership, bool>? filter = null);
    }
}
