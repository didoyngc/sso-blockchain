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
    public class MeetingTypesController : Controller
    {
        private IMeetingTypesService _meetingTypesService;
        public MeetingTypesController(IMeetingTypesService meetingTypesService)
        {
            _meetingTypesService = meetingTypesService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public JsonResult PagingAllMeetingTypeInfo(string searchText, int pageIndex, int pageSize)
        {
            List<MeetingTypes> model = new List<MeetingTypes>();
            model = _meetingTypesService.PagingAllMeetingTypeInfo(searchText == null ? "" : searchText, pageIndex, pageSize);
            if (model != null) { return Json(new SuccessDataResult<List<MeetingTypes>>(model)); }
            else return Json(new ErrorResult("Aradığınız kritere ait sonuç bulunamadı."));
        }
        public ActionResult MeetingTypesInfoUpdate(int id)
        {
            return PartialView(_meetingTypesService.GetMeetingTypes(id));
        }
        [HttpPost]
        public ActionResult MeetingTypesInfoUpdatePost(MeetingTypes meetingTypes)
        {
            if (meetingTypes.MeetingTypeID > 0)
            {
                _meetingTypesService.UpdateMeetingTypes(meetingTypes);
                return RedirectToAction("Index", "MeetingTypes");
            }
            _meetingTypesService.InsertMeetingTypes(meetingTypes);
            return RedirectToAction("Index", "MeetingTypes");
        }
        
    }
}
