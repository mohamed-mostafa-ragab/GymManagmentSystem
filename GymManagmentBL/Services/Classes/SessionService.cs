using AutoMapper;
using GymManagementSystemBLL.ViewModels.SessionViewModels;
using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels.SessionsViewModels;
using GymManagmentDAL.Entites;
using GymManagmentDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Services.Classes
{
    public class SessionService(IUnitOfWork unitOfWork, IMapper mapper) : ISessionService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly IMapper _mapper = mapper;

        public bool CreateSession(CreateSessionViewModel CreatedSession)
        {
            try
            {

                if (!IsTrainerExist(CreatedSession.TrainerId)
                    || !IsCategoryExist(CreatedSession.CategoryId)
                    || !IsDateTimeVaild(CreatedSession.StartDate,
                    CreatedSession.EndDate))
                    return false;
                if (CreatedSession.Capacity < 0 || CreatedSession.Capacity > 25)
                    return false;
                var SessionEntity = _mapper.Map<Session>(CreatedSession);
                _unitOfWork.GetRepo<Session>().Add(SessionEntity);
                return _unitOfWork.SaveChanges() > 0;

            }
            catch(Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }


        public IEnumerable<SessionViewModel> GetAllSessions()
        {
            var sessions = _unitOfWork.SessionRepo.GetAllSessionsWithDetails();
            if (sessions == null || !sessions.Any())
                return [];
            var sessionViewModels = _mapper.Map<IEnumerable<SessionViewModel>>(sessions);
            foreach (var item in sessionViewModels)
            {
                item.AvailableSlots = item.Capacity - _unitOfWork.SessionRepo.GetAvailableSlots(item.Id);
            }

            return sessionViewModels;

        }

        public SessionViewModel? GetSessionById(int id)
        {
            var session = _unitOfWork.SessionRepo.GetSessionWithDetailsById(id);
            if (session is null)
                return null;
            var sessionViewModel = _mapper.Map<SessionViewModel>(session);
            sessionViewModel.AvailableSlots=sessionViewModel.Capacity - _unitOfWork.SessionRepo.GetAvailableSlots(sessionViewModel.Id);
            return sessionViewModel;
        }
        public UpdateSessionViewModel? GetSessionForUpdate(int id)
        {
            var session = _unitOfWork.GetRepo<Session>().GetById(id);
            if (session is null)
                return null;
            if (!IsSessionAvailableforUpdate(session))
                return null;
            var sessionViewModel = _mapper.Map<UpdateSessionViewModel>(session);
            return sessionViewModel;
        }

        public bool UpdateSession(int id, UpdateSessionViewModel UpdatedSession)
        {
            try
            {
                var existingSession = _unitOfWork.GetRepo<Session>().GetById(id);
                if (!IsSessionAvailableforUpdate(existingSession!)) return false;
                if (!IsTrainerExist(UpdatedSession.TrainerId) ) return false;
                if (!IsDateTimeVaild(UpdatedSession.StartDate, UpdatedSession.EndDate)) return false;
                if (existingSession is null)
                    return false;
                _mapper.Map(UpdatedSession, existingSession);
                existingSession.UpdatedAt = DateTime.Now;
                _unitOfWork.GetRepo<Session>().Update(existingSession);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }

        public bool RemoveSession(int id)
        {
            try
            {
                var session = _unitOfWork.GetRepo<Session>().GetById(id);
                if (session is null)
                    return false;
                if (!IsSessionAvailableforRemoving(session)) return false;
                _unitOfWork.SessionRepo.Delete(session);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex);
                return false;
            }
        }

        public IEnumerable<TrainerSelectViewModel> GetAllTrainersForDropDown()
        {
            var Trainers = _unitOfWork.GetRepo<Trainer>().GetAll().
                Select(x => new TrainerSelectViewModel() { Id = x.Id, Name = x.Name });
           
            return Trainers;

        }

        public IEnumerable<CategorySelectViewModel> GetAllCategoriesForDropDown()
        {
            var Categories = _unitOfWork.GetRepo<Category>().GetAll().
                Select(x => new CategorySelectViewModel() { Id = x.Id, Name = x.CategoryName });
            
            return Categories;
        }
        #region HelperMethods

        private bool IsSessionAvailableforUpdate(Session session)
        {
            return session.StartDate > DateTime.Now && _unitOfWork.SessionRepo.GetAvailableSlots(session.Id) == 0;

        }
        private bool IsSessionAvailableforRemoving  (Session session)
        {
            return session.EndDate < DateTime.Now &&
                _unitOfWork.SessionRepo.GetAvailableSlots(session.Id) == 0;

        }
        private bool IsTrainerExist(int trainerId)
        {
            var trainer = _unitOfWork.GetRepo<Trainer>().GetById(trainerId);
            return trainer != null;
        }
        private bool IsCategoryExist(int categoryId)
        {
            var category = _unitOfWork.GetRepo<Category>().GetById(categoryId);
            return category != null;
        }
        private bool IsDateTimeVaild(DateTime startDate, DateTime endDate)
        {
            return startDate < endDate && DateTime.Now < startDate;
        }

        #endregion

    }
}
