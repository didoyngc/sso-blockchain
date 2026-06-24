using Business.Abstract;
using Business.Constants;
using Core.Utilities.Results;
using Entities.Concrete;
using Microsoft.AspNetCore.Mvc;
using System;

namespace WebUI.Controllers
{
    public class VotesController : Controller
    {
        private Session _session;
        private IVotesService _votesService;
        private IMeetingsService _meetingsService;
        private IMeetingTypesService _meetingsTypesService;
        private ITopicsService _topicsService;
        private IMeetingTopicFileService _meetingTopicFileService;
        public VotesController(IVotesService votesService, IMeetingsService meetingsService, IMeetingTypesService meetingTypesService, ITopicsService topicsService, IMeetingTopicFileService meetingTopicFileService)
        {
            _session = new Session();
            _votesService = votesService;
            _meetingsService = meetingsService;
            _meetingsTypesService = meetingTypesService;
            _topicsService = topicsService;
            _meetingTopicFileService = meetingTopicFileService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public JsonResult MemberVotePost(int id,int oy)
        {
            if (oy == 0)
            {
                _votesService.MemberUserVoteRetract(id);
                return Json(new SuccessResult("Oylama başarılı geri çekildi!"));
            }
            else { if (_votesService.MemberUseVote(id, oy)) { return Json(new SuccessResult("Üye oylama başarılı!")); } }
           
             return Json(new ErrorResult("Aradığınız kritere ait sonuç bulunamadı."));
        }
        public JsonResult MemberMeetingsInfo(string id)
        {
            AllMeetingInfo model = new AllMeetingInfo();
            model = _meetingsService.GetMeetingInfo(Int32.Parse(id));
            model.MeetingTypeName = _meetingsTypesService.GetMeetingType(model.DMTRId);
            DateTime aDate = model.Time;
            model.StringTime = aDate.ToString("dd/MM/yyyy HH:mm");
            model.topics = _topicsService.GetMeetingTopics(Int32.Parse(id));
            model.memberVotes = _votesService.GetMemberVotesList();
            int i = 0;
            foreach (var topic in model.topics)
            {
                model.topics[i].topicFiles = _meetingTopicFileService.GetMeetingTopicFile(topic.TopicID);
                i++;
            }

            if (model != null)
            {
                return Json(new SuccessDataResult<AllMeetingInfo>(model));
            }
            return Json(new ErrorResult("... bilgilerine ulaşılamadı."));
        }
    }
}
