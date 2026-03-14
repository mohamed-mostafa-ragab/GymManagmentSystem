using GymManagmentDAL.Entites;
using GymManagmentDAL.Repositories.Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repositories.Interfaces
{
    public interface IUnitOfWork
    {
        public ISessionRepo SessionRepo { get; }
        public IMembershipRepo MembershipRepo { get; }
        public IBookingRepo BookingRepo { get; }
        IGenericRepo<T> GetRepo<T>() where T : BaseEntity,new();
        int SaveChanges();


    }
}
