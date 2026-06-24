using Business.Abstract;
using Business.Constants;
using Business.Helpers;
using Core.Utilities.Results;
using Entities.Concrete;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace WebUI.Controllers
{
    public class MeetingUserController : Controller
    {
        private Session _session;
        private IMeetingMembersService _membersService;
        private IMeetingTypesService _meetingsTypesService;
        private ITopicsService _topicsService;
        private IMeetingsService _meetingsService;
        private IVotesService _votesService;
        private IMeetingTopicFileService _meetingTopicFileService;
        public MeetingUserController(IMeetingMembersService membersService, IMeetingTypesService meetingsTypesService, ITopicsService topicsService, IMeetingsService meetingsService, IVotesService votesService, IMeetingTopicFileService meetingTopicFileService)
        {
            _session = new Session();
            _membersService = membersService;
            _meetingsTypesService = meetingsTypesService;
            _topicsService = topicsService;
            _meetingsService = meetingsService;
            _votesService = votesService;
            _meetingTopicFileService = meetingTopicFileService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult MemberMeetings()
        {
            var user = _session.User;
            return View();
        }
        public JsonResult PagingAllMemberMeetingsInfo(string searchText)
        {
            List<AllMeetingInfo> model = new List<AllMeetingInfo>();
            model = _membersService.PagingAllMemberMeetingsInfo(searchText == null ? "" : searchText);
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
        public ActionResult GetMemberMeeting(int id)
        {
            ViewBag.Id = id;
            return View();
        }
    }
}
