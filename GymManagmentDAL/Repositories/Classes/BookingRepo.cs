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
    public class BookingRepo : GenericRepo<MemberSessions>, IBookingRepo
    {
        private readonly GymDbContext _dbContext;

        public BookingRepo(GymDbContext dbContext):base(dbContext)
        {
            _dbContext = dbContext;
        }
        public IEnumerable<MemberSessions> GetSessionsById(int sessionId)
        {
            return _dbContext.MemberSessions.Where(s => s.SessionId == sessionId)
                .Include(x=>x.Member).ToList();

        }
    }
}
