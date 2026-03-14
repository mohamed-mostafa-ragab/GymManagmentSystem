using GymManagmentBLL.ViewModels.TrainersViewModels;

namespace GymManagmentBLL.Services.Interfaces
{
    public interface ITrainerService
    {
        IEnumerable<TrainerViewModel> GetTrainers();
        bool CreateMember(TrainerTocreateViewModel trainerTocreate);
        TrainerViewModel? GetTrainerDetails(int TrainerId);
        TrainerToUpdateViewModel? GetTrainerToUpdate(int TrainerId);
        bool UpdateTrainer(int Id, TrainerToUpdateViewModel trainerToUpdate);
        bool RemoveTrainer(int TrainerId);
    }
}
