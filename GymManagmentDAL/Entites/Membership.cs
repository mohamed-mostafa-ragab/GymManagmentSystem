using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Entites
{
    public class Membership:BaseEntity
    {
        public DateTime EndDate { get; set; }
        public Member Member { get; set; } = null!;
        public int MemberId { get; set; }
        public Plan Plan { get; set; } = null!;
        public int PlanId { get; set; }
        public string Status {
            get
            {
                if (DateTime.Now >= EndDate)
                {
                    return "Expired";
                }
                else
                {
                    return "Active";
                }
            }
        }


    }
}
