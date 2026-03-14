using GymManagmentBLL.Services.Interfaces;
using GymManagmentBLL.ViewModels.MemberViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GymManagmentPL.Controllers
{
    [Authorize(Roles ="SuperAdmin")]
    public class MemberController(IMemberService memberService) : Controller
    {
        private readonly IMemberService _memberService = memberService;

        #region Get All Members

        public ActionResult Index()
        {
            var Members = _memberService.GetAllMembers();
            return View(Members);
        }
        #endregion

        #region Get Member data
        public ActionResult MemberDetails(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "ID Is Wrong";
                return RedirectToAction(nameof(Index));
            }
            var member = _memberService.GetMemberDetails(id);
            if (member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found";
                return RedirectToAction(nameof(Index));
            }

            return View(member);
        }
        public ActionResult HealthRecordDetails(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "ID Is Wrong";
                return RedirectToAction(nameof(Index));
            }
            var HealthRecord = _memberService.GetHealthRecordDetails(id);
            if (HealthRecord is null)
            {
                TempData["ErrorMessage"] = "Health Record Not Found";
                return RedirectToAction(nameof(Index));
            }
            return View(HealthRecord);
        }
        #endregion

        #region Create

        public ActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public ActionResult CreateMember(CreateMemberViewModel createdMember)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInVaild", "Check Data and Missing Fields");
                return View(nameof(Create), createdMember);
            }
            var res = _memberService.CreateMember(createdMember);
            if (res)
                TempData["SuccessMessage"] = "Member Created Successfully";
            else
                TempData["ErrorMessage"] = "Member Failed To Create";
            return RedirectToAction(nameof(Index));


        }

        #endregion

        #region Edit
        public ActionResult MemberEdit(int id)
        {
            if (id <= 0)
            {
                TempData["ErrorMessage"] = "ID wrong !!";
                return RedirectToAction(nameof(Index));
            }
            var Member = _memberService.GetMemberToUpdate(id);
            if (Member is null)
            {
                TempData["ErrorMessage"] = "Member not Found !!";
                return RedirectToAction(nameof(Index));
            }

            return View(Member);
        }
        [HttpPost]
        public ActionResult MemberEdit([FromRoute] int id, MemberToUpdateViewModel memberToUpdateView)
        {
            if (!ModelState.IsValid)
            {
                ModelState.AddModelError("DataInVaild", "Check Data and Missing Fields");
                return View(nameof(MemberEdit), memberToUpdateView);
            }
            var res = _memberService.UpdateMember(id, memberToUpdateView);
            if (res)
            {
                TempData["SuccessMessage"] = "Member Updated successfully";
            }
            else
            {
                TempData["SuccessMessage"] = "Member Not Updated";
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
            var Member = _memberService.GetMemberDetails(id);
            if (Member is null)
            {
                TempData["ErrorMessage"] = "Member Not Found !!";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Id=id;
            return View();

        }
        [HttpPost]
        public ActionResult DeleteConfirmed([FromForm]int id)
        {
            var res = _memberService.RemoveMember(id);

            if (res)
            {
                TempData["SuccessMessage"] = "Member Deleted successfully";
            }
            else
            {
                TempData["ErrorMessage"] = "Member Can't Be Removed";
            }
            return RedirectToAction(nameof(Index));

        }
        #endregion
    }
}
