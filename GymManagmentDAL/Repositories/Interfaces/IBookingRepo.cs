using GymManagmentDAL.Entites;

namespace GymManagmentDAL.Repositories.Interfaces
{
    public interface IBookingRepo:IGenericRepo<MemberSessions>
    {
        IEnumerable<MemberSessions> GetSessionsById(int sessionId);
    }
}
