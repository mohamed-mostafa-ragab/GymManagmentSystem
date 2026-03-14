using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.ViewModels.SessionsViewModels
{
    public class SessionViewModel
    {
        public int Id { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string TrainerName { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int Capacity { get; set; }
        public int AvailableSlots { get; set; }
        //Computed Property
        public string DateDisplay => $"{StartDate:MMM dd, yyyy h:mm tt} ";
        public string TimeDisplay => $"{StartDate:hh:mm tt} - {EndDate:hh:mm tt}";
        public TimeSpan Duration => EndDate - StartDate;
        public string Status
        {
            get
            {
                var now = DateTime.Now;
                if (now < StartDate)
                    return "Upcoming";
                else if (now >= StartDate && now <= EndDate)
                    return "Ongoing";
                else
                    return "Completed";
            }
        }
    }
}
