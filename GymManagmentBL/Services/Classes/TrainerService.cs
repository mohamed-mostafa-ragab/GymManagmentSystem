using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels.TrainersViewModels;
using GymManagmentDAL.Entites;
using GymManagmentDAL.Repositories.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.Services.Classes
{
    public class TrainerService(IUnitOfWork unitOfWork) : ITrainerService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;

        public IEnumerable<TrainerViewModel> GetTrainers()
        {
           var Trainers = _unitOfWork.GetRepo<Trainer>().GetAll();
            if (Trainers is null) { return Enumerable.Empty<TrainerViewModel>(); }
            return Trainers.Select(x => new TrainerViewModel
            {
                Id = x.Id,
                Name = x.Name,
                Email = x.Email,
                Phone = x.Phone,
                Specialties = x.Specialties.ToString()
            } );

        }
        public bool CreateMember(TrainerTocreateViewModel trainerTocreate)
        {
            try
            {
                if (IsPhoneExists(trainerTocreate.Phone) || IsEmailExists(trainerTocreate.Email) || trainerTocreate is null) return false;
                var trainer = new Trainer
                {
                    Name = trainerTocreate.Name,
                    Email = trainerTocreate.Email,
                    Phone = trainerTocreate.Phone,
                    Specialties = trainerTocreate.Specialties,
                    DateOfBirth=trainerTocreate.DateOfBrith,
                    Address = new Address
                    {
                        BuildingNumber = trainerTocreate.BuildingNumber,
                        Street = trainerTocreate.Street,
                        City = trainerTocreate.City,
                    }
                };
                _unitOfWork.GetRepo<Trainer>().Add(trainer);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception)
            {
                return false;

            }
        }
        public TrainerViewModel? GetTrainerDetails(int TrainerId)
        {
            var Trainer = _unitOfWork.GetRepo<Trainer>().GetById(TrainerId);
            if (Trainer is null) return null;
            return new TrainerViewModel
            {
                Name = Trainer.Name,
                Email = Trainer.Email,
                Phone = Trainer.Phone,
                DOB= Trainer.DateOfBirth.ToString(),
                Specialties = Trainer.Specialties.ToString(),
                Address = $"{Trainer.Address.BuildingNumber} , {Trainer.Address.Street} , {Trainer.Address.City}"
            };
        }

        public TrainerToUpdateViewModel? GetTrainerToUpdate(int TrainerId)
        {
            var Trainer = _unitOfWork.GetRepo<Trainer>().GetById(TrainerId);
            if (Trainer is null) return null;
            return new TrainerToUpdateViewModel
            {
                Name = Trainer.Name,
                Email = Trainer.Email,
                Phone = Trainer.Phone,
                Specialties = Trainer.Specialties,
                BuildingNumber = Trainer.Address.BuildingNumber,
                Street = Trainer.Address.Street,
                City = Trainer.Address.City
            };
        }

        public bool UpdateTrainer(int Id, TrainerToUpdateViewModel trainerToUpdate)
        {
            try
            {
                var trainer = _unitOfWork.GetRepo<Trainer>().GetById(Id);
                if (trainer is null || trainerToUpdate is null) return false;
                if (IsEmailExists(trainerToUpdate.Email,Id) || IsPhoneExists(trainerToUpdate.Phone,Id)) return false;
                
                trainer.Email = trainerToUpdate.Email;
                trainer.Phone = trainerToUpdate.Phone;
                trainer.Specialties = trainerToUpdate.Specialties;
                trainer.Address.BuildingNumber = trainerToUpdate.BuildingNumber;
                trainer.Address.Street = trainerToUpdate.Street;
                trainer.Address.City = trainerToUpdate.City;
                trainer.UpdatedAt = DateTime.Now;
                _unitOfWork.GetRepo<Trainer>().Update(trainer);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
        public bool RemoveTrainer(int TrainerId)
        {
            try
            {
                var trainer = _unitOfWork.GetRepo<Trainer>().GetById(TrainerId);
                if (trainer is null) return false;
                var Sessions = _unitOfWork.GetRepo<Session>().GetAll(x => x.TrainerId == TrainerId && x.StartDate > DateTime.Now);
                if (Sessions.Any()) return false;
                _unitOfWork.GetRepo<Trainer>().Delete(trainer);
                return _unitOfWork.SaveChanges() > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }
        private bool IsEmailExists(string email, int currentId)
        {
            return _unitOfWork.GetRepo<Trainer>()
                .GetAll(m => m.Email == email && m.Id != currentId)
                .Any();
        }

        private bool IsPhoneExists(string phone, int currentId)
        {
            return _unitOfWork.GetRepo<Trainer>()
                .GetAll(m => m.Phone == phone && m.Id != currentId)
                .Any();
        }
        private bool IsEmailExists(string Email)
        {
            if (string.IsNullOrEmpty(Email)) return false;
            return _unitOfWork.GetRepo<Member>().GetAll(m => m.Email == Email).Any();
        }
        private bool IsPhoneExists(string Phone)
        {
            if (string.IsNullOrEmpty(Phone)) return false;
            return _unitOfWork.GetRepo<Member>().GetAll(m => m.Phone == Phone).Any();
        }


    }
}
