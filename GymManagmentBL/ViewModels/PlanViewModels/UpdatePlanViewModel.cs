using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.ViewModels.PlanViewModels
{
    public class UpdatePlanViewModel
    {
        [Required(ErrorMessage ="Is Required")]
        [StringLength(50,ErrorMessage ="Should be less than 50")]
        public string PlanName { get; set; } = null!;

        [Required(ErrorMessage = "Is Required")]
        [StringLength(200,MinimumLength =5, ErrorMessage = "Should be less than 200")]

        public string Description { get; set; } = null!;

        [Required(ErrorMessage = "Is Required")]
        [Range(1,365,ErrorMessage ="Must br Between 1 and 365")]
        public int DurationDays { get; set; }

        [Required(ErrorMessage = "Is Required")]
        [Range(0.1, 10000, ErrorMessage = "Must br Between 1 and 10000")]
        public decimal Price { get; set; }



    }
}
