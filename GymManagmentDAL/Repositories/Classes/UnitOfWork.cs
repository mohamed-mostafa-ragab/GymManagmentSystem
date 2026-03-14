using GymManagmentDAL.Data.Contexts;
using GymManagmentDAL.Entites;
using GymManagmentDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentDAL.Repositories.Classes
{
    public class UnitOfWork(GymDbContext dbContext, ISessionRepo sessionRepo, IMembershipRepo membershipRepo,IBookingRepo BookingRepo) : IUnitOfWork
    {
        private readonly Dictionary<Type, object> _repos = new();
        private readonly GymDbContext _dbContext = dbContext;

        public ISessionRepo SessionRepo { get; } = sessionRepo;

        public IMembershipRepo MembershipRepo { get; } = membershipRepo;

        public IBookingRepo BookingRepo { get; } = BookingRepo;

        public IGenericRepo<T> GetRepo<T>() where T : BaseEntity, new()
        {
            var Type = typeof(T);
            if (_repos.TryGetValue(Type,out var repo))
                return (IGenericRepo<T>) repo;
            var newRepo = new GenericRepo<T>(_dbContext);
            _repos.Add(Type, newRepo);
            return newRepo;
        }

        public int SaveChanges()
        {
           return _dbContext.SaveChanges();
        }
    }
}
