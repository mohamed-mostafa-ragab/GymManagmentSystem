using GymManagmentDAL.Data.Contexts;
using GymManagmentDAL.Entites;
using GymManagmentDAL.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repositories.Classes
{
    public class MembershipRepo : GenericRepo<Membership>, IMembershipRepo
    {
        private readonly GymDbContext _context;
        public MembershipRepo(GymDbContext dbContext) : base(dbContext)
        {
            _context = dbContext;
        }

        public IEnumerable<Membership> GetAllMembershipsWithMemberAndPlanNames(Func<Membership, bool>? filter = null)
        {
            var Memberships = _context.Memberships
                .Include(m => m.Member)
                .Include(m => m.Plan)
                .Where(filter ??(_=>true));
            return Memberships;

        }

        public Membership GetMembershipToDelete(Func<Membership, bool>?filter = null)
        {
                var Membership = _context.Memberships.FirstOrDefault( filter ??(_=>true));
            return Membership!;
        }
        
    }
}
