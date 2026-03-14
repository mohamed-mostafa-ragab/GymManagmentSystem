using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Entites
{
    public class Member:GymUser
    {
        //Join Date is Created At 
        public string photo { get; set; } = null!;

        public HealthRecord HealthRecord { get; set; } = null!;

        public ICollection<Membership> Memberships { get; set; } = null!;
        public ICollection<MemberSessions> MemberSessions { get; set; } = null!;
    }
}
