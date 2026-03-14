namespace GymManagmentBLL.ViewModels.TrainersViewModels
{
    public class TrainerViewModel
    {
        public int Id { get; set; }
        public string Name { get; set; } = null!;
        public string Email { get; set; } = null!;
        public string Phone { get; set; } = null!;
        public string Specialties { get; set; } = null!;
        public string? DOB { get; set; }
        public string? Address { get; set; }

    }
}
