using Business.Abstract;
using Business.Constants;
using Core.Utilities.Results;
using Entities.Concrete;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System;

namespace WebUI.Controllers
{
    public class ReporterController : Controller
    {
        private Session _session;
        private IReporterService _reporterService;
        private IMeetingTypesService _meetingsTypesService;
        private ITopicsService _topicsService;
        public ReporterController(IReporterService reporterService, IMeetingTypesService meetingsTypesService, ITopicsService topicsService)
        {
            _session = new Session();
            _reporterService = reporterService;
            _meetingsTypesService = meetingsTypesService;
            _topicsService = topicsService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public JsonResult PagingAllReporterMeetingsInfo(string searchText)
        {
            List<AllMeetingInfo> model = new List<AllMeetingInfo>();
            model = _reporterService.PagingAllReporterMeetingsInfo(searchText == null ? "" : searchText);
            foreach (var i in model)
            {
                DateTime aDate = i.Time;
                i.StringTime = aDate.ToString("dd/MM/yyyy HH:mm");
                i.MeetingTypeName = _meetingsTypesService.GetMeetingType(i.DMTRId);
                i.ToplantiStatus = Methods.GetMeetingStatus(i.ToplantiDurumu);
                i.ToplantiStatusColor = Methods.GetMeetingStatusColor(i.ToplantiDurumu);
                i.topics = _topicsService.GetAllTopics(i.MeetingID);
            }
            if (model != null) { return Json(new SuccessDataResult<List<AllMeetingInfo>>(model)); }
            else return Json(new ErrorResult("Aradığınız kritere ait sonuç bulunamadı."));
        }
    }
}
