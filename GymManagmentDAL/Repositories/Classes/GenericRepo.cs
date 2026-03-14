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
    public class GenericRepo<T>(GymDbContext dbContext) : IGenericRepo<T> where T : BaseEntity, new()
    {
        private readonly GymDbContext _dbContext = dbContext;

        public void Add(T entity)
        {
            _dbContext.Set<T>().Add(entity);
        }

        public void Delete(T Entity)
        {
           
            
            _dbContext.Set<T>().Remove(Entity!);
         
        }

        public IEnumerable<T> GetAll(Func<T, bool>? Condition = null)
        {
            if (Condition is  null) return _dbContext.Set<T>().AsNoTracking().ToList();
            else return _dbContext.Set<T>().AsNoTracking().Where(Condition).ToList();
        }

        public T? GetById(int id) => _dbContext.Set<T>().Find(id);

        public void Update(T entity)=>
            _dbContext.Set<T>().Update(entity);
        
    }
}
