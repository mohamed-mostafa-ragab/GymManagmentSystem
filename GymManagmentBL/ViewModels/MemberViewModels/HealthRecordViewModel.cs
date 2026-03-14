using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.ViewModels.MemberViewModels
{
    public class HealthRecordViewModel
    {
        [Required(ErrorMessage ="Height Is Required")]
        [Range(0.1,300,ErrorMessage ="Height Between 0.1 and 300")]
        public decimal Height { get; set; }


        [Required(ErrorMessage = "Weight Is Required")]
        [Range(0.1, 500, ErrorMessage = "Weight Between 0.1 and 500")]
        public decimal Weight { get; set; }

        [Required(ErrorMessage = "Blood Type Is Required")]
        [StringLength(3, ErrorMessage = "Blood Type  Can't Exceed 3 Characters")]
        public string BloodType { get; set; } = null!;

        public string? Note { get; set; }
    }
}
