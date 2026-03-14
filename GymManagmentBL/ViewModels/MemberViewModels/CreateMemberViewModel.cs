using GymManagmentDAL.Entites.Enums;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GymManagmentBLL.ViewModels.MemberViewModels
{
    public class CreateMemberViewModel
    {
        [Required(ErrorMessage ="Name Is Required")]
        [StringLength(50,MinimumLength =2, ErrorMessage = "Name Can't Exceed 50 Characters and Less than 2")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "Name Can Only Contain Letters and Spaces")]
        public string Name { get; set; } = null!;

        [Required(ErrorMessage = "Email Is Required")]
        [EmailAddress(ErrorMessage = "Invalid Email Address")]
        [StringLength(100,MinimumLength = 5, ErrorMessage = "Email Can't Exceed 100 Characters")]
        [DataType(DataType.EmailAddress)]
        public string Email { get; set; } = null!;

        [Required(ErrorMessage = "Phone Is Required")]
        [Phone(ErrorMessage = "Invalid Phone Number")]
        [RegularExpression(@"^(011|012|010|015)\d{8}$", ErrorMessage = "Phone Number Must Be In Egyptian Format")]
        public string Phone { get; set; } = null!;

        [Required(ErrorMessage ="Photo Is Required !")]
        [Display(Name="Profile Photo")]
        public IFormFile  PhotoFile { get; set; }=null!;

        [Required(ErrorMessage = "DateOfBrith Is Required")]
        [DataType(DataType.Date)]
        public DateOnly DateOfBirth { get; set; }

        [Required(ErrorMessage ="Gender is Required")]
        public Gender Gender { get; set; }

        [Required(ErrorMessage = "Building Number is Required")]
        [Range(1, 9000, ErrorMessage = "Building Number Must Be A Positive Integer")]
        public int BuildingNumber { get; set; }

        [Required(ErrorMessage = "Street is Required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "Street Can't Exceed 100 Characters and Less than 2")]
        public string Street { get; set; } = null!;

        [Required(ErrorMessage = "City is Required")]
        [StringLength(30, MinimumLength = 2, ErrorMessage = "City Can't Exceed 100 Characters and Less than 2")]
        [RegularExpression(@"^[a-zA-Z\s]+$", ErrorMessage = "City Can Only Contain Letters and Spaces")]
        public string City { get; set; } = null!;

        [Required(ErrorMessage = "Health Record is Required")]
        public HealthRecordViewModel HealthRecordViewModel { get; set; } = null!;
    }
}
