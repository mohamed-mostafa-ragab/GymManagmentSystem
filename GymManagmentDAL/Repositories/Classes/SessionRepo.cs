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
    public class SessionRepo(GymDbContext dbContext) : GenericRepo<Session>(dbContext), ISessionRepo
    {
        private readonly GymDbContext _dbContext = dbContext;

        public IEnumerable<Session> GetAllSessionsWithDetails()
            => _dbContext.Sessions
                 .Include(s => s.Category)
                 .Include(s => s.Trainer);
    

        public int GetAvailableSlots(int sessionId)
            =>_dbContext.MemberSessions.Count(ms => ms.SessionId == sessionId);

        public Session? GetSessionWithDetailsById(int id)
        {
            return _dbContext.Sessions
                 .Include(s => s.Category)
                 .Include(s => s.Trainer)
                 .FirstOrDefault(s => s.Id == id);
        }
    }
}
