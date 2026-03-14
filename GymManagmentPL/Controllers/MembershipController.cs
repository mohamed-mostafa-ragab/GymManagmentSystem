using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels.MemberShipViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentPL.Controllers
{
    public class MembershipController(IMembershipService membershipService) : Controller
    {
        private readonly IMembershipService _membershipService = membershipService;

        public IActionResult Index()
        {
            var res = _membershipService.GetAllMemberships();
            return View(res);
        }
        public IActionResult Create()
        {
            LoadDropDownLists();
            return View();
        }
        [HttpPost]
        public IActionResult Create(CreateMembershipViewModel createdMembership)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Failed to create membership. Please try again.";
                LoadDropDownLists();
                return View(createdMembership);
            }
            var res = _membershipService.CreateMembership(createdMembership);
            if (res)
               {
                TempData["SuccessMessage"] = "Created SuccessFully";
                return RedirectToAction("Index"); }
            else
            {
                TempData["ErrorMessage"]= "Failed to create membership. Please try again.";
                LoadDropDownLists();
                return View(createdMembership);
            }

        }
        public IActionResult Cancel(int id)
        {
            var res = _membershipService.CancelMembership(id);
            if (res)
            {
                TempData["SuccessMessage"] = "Canceled SuccessFully";
                return RedirectToAction("Index");
            }
            else
            {
                TempData["ErrorMessage"] = "Failed to cancel membership. Please try again.";
                return RedirectToAction("Index");
            }
        }

        #region HelperMethods
        public void LoadDropDownLists()
        {
            var plans = _membershipService.GetAllPlanSelectList();
            var members = _membershipService.GetAllMemberSelectList();
            ViewBag.Plans = new SelectList(plans, "Id", "Name");
            ViewBag.Members = new SelectList(members, "Id", "Name");
        }
        #endregion
    }
}
