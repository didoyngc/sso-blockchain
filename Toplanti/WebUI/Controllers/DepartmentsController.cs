using Business.Abstract;
using Core.Utilities.Results;
using Entities.Concrete;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebUI.Controllers
{
    public class DepartmentsController : Controller
    {
        private IDepartmentsService _departmentsService;
        private IMeetingTypesService _meetingTypesService;
        private IDepartmentMeetingTypeRelService _departmentMeetingTypeRelService;
        public DepartmentsController(IDepartmentsService departmentsService, IMeetingTypesService meetingTypesService, IDepartmentMeetingTypeRelService departmentMeetingTypeRelService)
        {
            _departmentsService = departmentsService;
            _meetingTypesService = meetingTypesService;
            _departmentMeetingTypeRelService = departmentMeetingTypeRelService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public JsonResult PagingAllDepartmensInfo(string searchText, int pageIndex, int pageSize)
        {
            List<Departments> model = new List<Departments>();
            model = _departmentsService.PagingAllDepartmentsInfo(searchText == null ? "" : searchText, pageIndex, pageSize);
            if (model != null) { return Json(new SuccessDataResult<List<Departments>>(model)); }
            else return Json(new ErrorResult("Aradığınız kritere ait sonuç bulunamadı."));
        }
        public ActionResult DepartmentsInfoUpdate(int id)
        {
            return PartialView(_departmentsService.GetDepartments(id));
        }
        [HttpPost]
        public ActionResult DepartmentsInfoUpdatePost(Departments departments)
        {
            if (departments.DepartmentID>0)
            {
                _departmentsService.UpdateDepartments(departments);
                return RedirectToAction("Index", "Departments");
            }
            _departmentsService.InsertDepartments(departments);
            return RedirectToAction("Index", "Departments");
        }
        public ActionResult DepartmentsInsert()
        {
            return PartialView();
        }
        [HttpPost]
        public ActionResult DepartmentsInsertPost(Departments departments)
        {
            if (ModelState.IsValid)
            {
                _departmentsService.InsertDepartments(departments);
                return RedirectToAction("Index", "Departments");
            }
            return RedirectToAction("Index", "Departments");
        }
        public ActionResult DepartmentsMeetingTypeRel(int id)
        {
            var meetingType = _meetingTypesService.GetAllMeetingType();
            ViewBag.MeetingType = meetingType;
            ViewBag.DepartmentId = id;
            return PartialView(_departmentsService.GetDepartmentMeetingTypeRel(id));
        }
        public ActionResult DepartmentsMeetingTypeRelInsert(int id)
        {
            var meetingType = _meetingTypesService.GetNotMeetingType(id);
            ViewBag.MeetingType = meetingType;
            ViewBag.DepartmentId = id;
            return PartialView(_departmentsService.DepartmentMeetingTypeRel(id));
        }
        public ActionResult DepartmentsMeetingTypeRelInsertPost(DepartmentMeetingTypeRel departmentMeetingTypeRel)
        {
            if (departmentMeetingTypeRel.DMTRelID > 0) { _departmentMeetingTypeRelService.UpdateDepartmentMeetingTypeRel(departmentMeetingTypeRel); }
            else 
            _departmentMeetingTypeRelService.InsertDepartmentMeetingTypeRel(departmentMeetingTypeRel);
            return RedirectToAction("Index", "Departments");
        }
        public ActionResult DepartmentsMeetingTypeRelUpdate(int id)
        {
            ViewBag.DMTRelID = id;
            return PartialView(_departmentsService.DepartmentMeetingTypeRelByDMTRelID(id));
        }
    }
}
