using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels;
using GymManagmentDAL.Entites;
using GymManagmentDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Services.Classes
{
    public class AnalyticsService(IUnitOfWork unitOfWork) : IAnalyticsService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public AnalyticsViewModel GetAnalyticsData()
        {
            AnalyticsViewModel analyticsData = new AnalyticsViewModel();
            analyticsData.ActiveMembers = _unitOfWork.GetRepo<Membership>().GetAll(x=>x.Status=="Active").Count();
            analyticsData.TotalMembers = _unitOfWork.GetRepo<Member>().GetAll().Count();
            analyticsData.TotalTrainers = _unitOfWork.GetRepo<Trainer>().GetAll().Count();
            analyticsData.UpcomingSessions = _unitOfWork.GetRepo<Session>().GetAll(s => s.StartDate > DateTime.Now).Count();
            analyticsData.OngoingSessions = _unitOfWork.GetRepo<Session>().GetAll(s => s.StartDate <= DateTime.Now && s.EndDate >= DateTime.Now).Count();
            analyticsData.CompletedSessions = _unitOfWork.GetRepo<Session>().GetAll(s => s.EndDate < DateTime.Now).Count();
            return analyticsData;
        }
    }
}
