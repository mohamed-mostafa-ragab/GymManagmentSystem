using GymManagmentBLL.Services.Classes;
using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels.TrainersViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentPL.Controllers
{
    [Authorize(Roles = "SuperAdmin")]
    public class TrainerController(ITrainerService TrainerService) : Controller
    {
        private readonly ITrainerService _trainerService = TrainerService;

        #region Get All Trainers
        public ActionResult Index()
        {
            var Trainers = _trainerService.GetTrainers();
            return View(Trainers);
        }

        #endregion

        #region TrainerDate
        public ActionResult TrainerDetails(int id)
        {
            if (id <= 0) {
                TempData["ErrorMessage"] = "Id is Wrong";
                return RedirectToAction("Index");
            }
            var trainer =_trainerService.GetTrainerDetails(id);
            if (trainer == null)
            {
                TempData["ErrorMessage"] = "Trainer not Found";
                return RedirectToAction("Index");
            }
            return View(trainer);
        }
        #endregion

        #region Create Trainer
        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateTrainer( TrainerTocreateViewModel trainerTocreateViewModel)
        {
            if(!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInVaild", "Check Data and Missing Fields");
                return View(nameof(Create), trainerTocreateViewModel); 
            }
           var res= _trainerService.CreateMember(trainerTocreateViewModel);
            if (res)
                TempData["SuccessMessage"] = "Trainer Created Successfully";
            else
                TempData["ErrorMessage"] = "Trainer Failed To Create";
            return RedirectToAction(nameof(Index));

        }

        #endregion

        #region Edit
        public ActionResult Edit( int id )
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "ID wrong !!";
                return RedirectToAction(nameof(Index));
            }
            var Trainer = _trainerService.GetTrainerToUpdate(id);
            if (Trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer not Found !!";
                return RedirectToAction(nameof(Index));
            }

            return View(Trainer);
        }
        [HttpPost]
        public ActionResult Edit([FromRoute] int id, TrainerToUpdateViewModel trainerToUpdateViewModel)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInVaild", "Check Data and Missing Fields");
                return View(nameof(Edit), trainerToUpdateViewModel);
            }
            var res= _trainerService.UpdateTrainer(id, trainerToUpdateViewModel);
            if (res)
            {
                TempData["SuccessMessage"] = "Trainer Updated successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Trainer Not Updated";
            }
            return RedirectToAction(nameof(Index));
        }
        #endregion

        #region Delete

        public ActionResult Delete(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "ID wrong !!";
                return RedirectToAction(nameof(Index));
            }
            var trainer = _trainerService.GetTrainerDetails(id);
            if (trainer is null)
            {
                TempData["ErrorMessage"] = "Trainer Not Found !!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Id = id;
            return View();
        }
        [HttpPost]
        public ActionResult DeleteConfirmed([FromForm]int id)
        {
            var res =_trainerService.RemoveTrainer(id);
           
                if (res)
                {
                    TempData["SuccessMessage"] = "Trainer Deleted successfully";
                }
                else
                {
                    TempData["ErrorMessage"] = "Trainer Can't Be Removed";
                }
            return RedirectToAction(nameof(Index));
        }

        #endregion

    }
}
