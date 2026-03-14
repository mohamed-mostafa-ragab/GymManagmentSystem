using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels.PlanViewModels;
using GymManagmentDAL.Entites;
using GymManagmentDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Services.Classes
{
    public class PlanService(IUnitOfWork unitOfWork) : IPlanService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public IEnumerable<PlanViewModel> GetAllPlans()
        {
            var Plans = _unitOfWork.GetRepo<Plan>().GetAll();
            if (Plans == null || !Plans.Any())
            {
                return Enumerable.Empty<PlanViewModel>();
            }
            var PlansViewModels = Plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            });
            return PlansViewModels;
        }

        public PlanViewModel? GetPlanById(int id)
        {
            var Plan = _unitOfWork.GetRepo<Plan>().GetById(id);
            if (Plan == null) return null;
            return new PlanViewModel
            {
                Id = id,
                Name = Plan.Name,
                Description = Plan.Description,
                DurationDays = Plan.DurationDays,
                Price = Plan.Price,
                IsActive = Plan.IsActive
            };
        }

        public UpdatePlanViewModel? GetPlanToUpdate(int PlanId)
        {
            var Plan = _unitOfWork.GetRepo<Plan>().GetById(PlanId);
            if (Plan == null || Plan.IsActive==false || HasActiveMemberShips(PlanId)) return null;

            return new UpdatePlanViewModel
            {
                PlanName = Plan.Name,
                Description = Plan.Description,
                DurationDays = Plan.DurationDays,
                Price = Plan.Price
            };
        }

        public bool UpdatePlan(int PlanId, UpdatePlanViewModel UpdatedPlan)
        {
            var Plan = _unitOfWork.GetRepo<Plan>().GetById(PlanId);
            if (Plan == null || Plan.IsActive == false || HasActiveMemberShips(PlanId)) return false;
            //Plan.Name = UpdatedPlan.Name;
            try
            {
                Plan.Description = UpdatedPlan.Description;
                Plan.DurationDays = UpdatedPlan.DurationDays;
                Plan.Price = UpdatedPlan.Price;
                Plan.UpdatedAt = DateTime.Now;
                _unitOfWork.GetRepo<Plan>().Update(Plan);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }
        public bool ToggleStatus(int PlanId)
        {
            var Plan =_unitOfWork.GetRepo<Plan>().GetById(PlanId);
            if (Plan == null || HasActiveMemberShips(PlanId)) return false;
            Plan.IsActive = !Plan.IsActive;
            Plan.UpdatedAt = DateTime.Now;
            try
            {
                _unitOfWork.GetRepo<Plan>().Update(Plan);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch
            {
                return false;
            }
        }


        private bool HasActiveMemberShips(int PlanId)
        {
            var ActiveMemberShips = _unitOfWork.GetRepo<Membership>().GetAll(m => m.PlanId == PlanId && m.Status=="Active");
            return ActiveMemberShips != null && ActiveMemberShips.Any();
        }

       
    }
}
