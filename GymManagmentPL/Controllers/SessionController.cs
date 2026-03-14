using GymManagementSystemBLL.ViewModels.SessionViewModels;
using GymManagmentBLL.Services.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GymManagmentPL.Controllers
{
    [Authorize]
    public class SessionController(ISessionService sessionService) : Controller
    {
        private readonly ISessionService _sessionService = sessionService;

        #region Get All Sessions
        public ActionResult Index()
        {
            var Sessions = _sessionService.GetAllSessions();
            return View(Sessions);
        }
        #endregion

        #region Get Details
        public ActionResult Details(int Id) 
        {
            if(Id <= 0)
            {
                TempData["ErrorMessage"] = "ID is wrong!!";
                return RedirectToAction("Index");
            }
            var Session=_sessionService.GetSessionById(Id);
            if (Session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found !!";
                return RedirectToAction("Index");

            }
            return View(Session);

        }
        #endregion

        #region Create Session
        public ActionResult Create()
        {
            DropDowns();
            return View();
        }
        [HttpPost]
        public ActionResult Create(CreateSessionViewModel createSessionView)
        {
            if (!ModelState.IsValid) {
                DropDowns();
                TempData["ErrorMessage"] = "Missing Fileds";
                return View(createSessionView);
            }
            var res = _sessionService.CreateSession(createSessionView);
            if (res)
                { 
                TempData["SuccessMessage"] = "Session Created Successfully"; 
                return RedirectToAction(nameof(Index));
            
            }
            else
               {
                TempData["ErrorMessage"] = "Session Failed To Create";
                DropDowns();
                return View(createSessionView);
            }
        }
        #endregion

        #region Edit
        public ActionResult Edit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "ID is wrong";
                return RedirectToAction("Index");

            }
            var Session = _sessionService.GetSessionForUpdate(id);
            if (Session is null) {
                TempData["ErrorMessage"] = "Session Not Avaliable";
                return RedirectToAction("Index");

            }
            var Trainers = _sessionService.GetAllTrainersForDropDown();
            ViewBag.Trainers = ViewBag.Trainers = new SelectList(Trainers, "Id", "Name"); 
            return View(Session);
        }
        [HttpPost]
        public ActionResult Edit([FromRoute] int id,UpdateSessionViewModel updateSession )
        {
            if (!ModelState.IsValid)
            {
                var Trainers = _sessionService.GetAllTrainersForDropDown();
                ViewBag.Trainers = ViewBag.Trainers = new SelectList(Trainers, "Id", "Name"); ;
                TempData["ErrorMessage"] = "Filed To Edit";
                return View(nameof(Edit),updateSession);
            }
            var res = _sessionService.UpdateSession(id,updateSession);
            if (res)
            {
                TempData["SuccessMessage"] = "Session Updated successfully";

            }
            else
            {
                TempData["SuccessMessage"] = "Session Not Updated";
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
            var Session = _sessionService.GetSessionById(id);
            if (Session is null)
            {
                TempData["ErrorMessage"] = "Session Not Found !!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Id = id;
            return View();
        }

        public ActionResult DeleteConfirmed([FromForm]int id)
        {
            var res =_sessionService.RemoveSession(id);
            if (res)
            {
                TempData["SuccessMessage"] = "Session Deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Session Can't Be Removed";
            }
            return RedirectToAction(nameof(Index));

        }
        #endregion

        #region Helper
        private void DropDowns()
        {
            var Categories = _sessionService.GetAllCategoriesForDropDown();
            ViewBag.Categories = new SelectList(Categories, "Id", "Name");
            var Trainers = _sessionService.GetAllTrainersForDropDown();
            ViewBag.Trainers = ViewBag.Trainers = new SelectList(Trainers, "Id", "Name"); ;
        }
        #endregion
    }
}
