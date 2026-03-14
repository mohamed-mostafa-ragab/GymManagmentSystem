using GymManagmentDAL.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repositories.Interfaces
{
    public interface ISessionRepo: IGenericRepo<Session>
    {
        IEnumerable<Session> GetAllSessionsWithDetails();
        int GetAvailableSlots(int sessionId);
        Session? GetSessionWithDetailsById(int id);

    }
}
