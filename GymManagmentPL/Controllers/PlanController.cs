using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels.PlanViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentPL.Controllers
{
    [Authorize]
    public class PlanController(IPlanService planService) : Controller
    {
        private readonly IPlanService _planService = planService;
        #region Get All
        public ActionResult Index()
        {
            var Plans = _planService.GetAllPlans();
            return View(Plans);
        }
        #endregion

        #region Details
        public ActionResult Details(int id) 
        {
            if(id <=0)
            {
                TempData["ErrorMessage"] = "Id is Wrong !!!";
                return RedirectToAction(nameof(Index));
            }

            var plan =_planService.GetPlanById(id);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Id is Wrong !!!";
                return RedirectToAction(nameof(Index));
            }
            return View(plan);
        
        }

        #endregion

        #region Edit
        public ActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id is Wrong !!!";
                return RedirectToAction(nameof(Index));
            }

            var plan = _planService.GetPlanToUpdate(id);
            if (plan == null)
            {
                TempData["ErrorMessage"] = "Plan Can not Updated !!!";
                return RedirectToAction(nameof(Index));
            }


            return View(plan);
        }
        [HttpPost]
        public ActionResult Edit([FromRoute] int id ,UpdatePlanViewModel planView)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("WrongData", "Check Data and Missing Fields");
                return View(nameof(Edit), planView);
            }
            var res =_planService.UpdatePlan(id, planView);

            if (res)
            {
                TempData["SuccessMessage"] = "Plan Updated successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Plan Not Updated";
            }
            return RedirectToAction(nameof(Index));
        }

        #endregion

        #region Activate
        [HttpPost]
        public ActionResult Activate([FromRoute]int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "Id is Wrong !!!";
                return RedirectToAction(nameof(Index));
            }
            var res= _planService.ToggleStatus(id);
            if (res)
            {
                TempData["SuccessMessage"] = "Plan Status Deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Plan Status Not Deleted";
            }
            return RedirectToAction(nameof(Index));


        }
        #endregion
    }
}
