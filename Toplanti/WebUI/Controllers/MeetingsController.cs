using Business.Abstract;
using Business.Constants;
using Core.Utilities.Results;
using Entities.Concrete;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.IO;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading.Tasks;
using WebUI.Helpers;

namespace WebUI.Controllers
{
    public class MeetingsController : Controller
    {
        private Session _session;
        private IMeetingsService _meetingsService;
        private IDepartmentsService _departmentsService;
        private IMeetingTypesService _meetingsTypesService;
        private IUsersService _usersService;
        private IDefaultMeetingTypeMembersService _defaultMeetingTypeMembersService;
        private IMeetingMembersService _meetingsMembersService;
        private ITopicsService _topicsService;
        private IMeetingTopicFileService _meetingTopicFileService;
        private IMemberTypesService _memberTypesService;
        public MeetingsController(IMeetingsService meetingsService, IDepartmentsService departmentsService, IMeetingTypesService meetingTypesService,
            IUsersService usersService, IDefaultMeetingTypeMembersService defaultMeetingTypeMembersService, IMeetingMembersService meetingsMembersService, ITopicsService topicsService, IMeetingTopicFileService meetingTopicFileService, IMemberTypesService memberTypesService)
        {
            _session = new Session();
            _meetingsService = meetingsService;
            _departmentsService = departmentsService;
            _meetingsTypesService = meetingTypesService;
            _usersService = usersService;
            _defaultMeetingTypeMembersService = defaultMeetingTypeMembersService;
            _meetingsMembersService = meetingsMembersService;
            _topicsService = topicsService;
            _meetingTopicFileService = meetingTopicFileService;
            _memberTypesService = memberTypesService;
        }
        public IActionResult Index()
        {
            return View();
        }
        public JsonResult PagingAllMeetingsInfo(string searchText)
        {
            List<AllMeetingInfo> model = new List<AllMeetingInfo>();
            model = _meetingsService.PagingAllMeetingsInfo(searchText == null ? "" : searchText);
            foreach (var i in model)
            {
                DateTime aDate = i.Time;
                i.StringTime=aDate.ToString("dd/MM/yyyy HH:mm");
                i.MeetingTypeName= _meetingsTypesService.GetMeetingType(i.DMTRId);
                i.ToplantiStatus= Methods.GetMeetingStatus(i.ToplantiDurumu);
                i.ToplantiStatusColor = Methods.GetMeetingStatusColor(i.ToplantiDurumu);
                i.topics = _topicsService.GetAllTopics(i.MeetingID);
            }
            if (model != null) { return Json(new SuccessDataResult<List<AllMeetingInfo>>(model)); }
            else return Json(new ErrorResult("Aradığınız kritere ait sonuç bulunamadı."));
        }
        public JsonResult GetMeetingDetail(int id)
        {
           var model = _meetingsService.GetMeetingInfo(id);
           if (model != null) { return Json(new SuccessDataResult<AllMeetingInfo>(model)); }
           else return Json(new ErrorResult("Aradığınız kritere ait sonuç bulunamadı."));
        }
        public JsonResult GetAllUsersDetail(int id, string searchText)
        {
            if (id > 0) {
                ViewBag.meetingId = id;
                MembersUsers membersUsers = new MembersUsers();
                var meetingModel = _meetingsService.GetDmtrIdNumber(id);
                var usersModel = _usersService.GetAllUsers(searchText == null ? "" : searchText);
                var memberModel = _meetingsMembersService.GetMeetingMembers(id);
                if(usersModel!=null && usersModel.Count > 0) {
                    foreach (var i in usersModel)
                    {
                        string username = i.Mail.Split('@')[0];
                        i.EncryptedUserId = username;
                    }
                    membersUsers.users = usersModel;
                }
               
                if(memberModel != null && memberModel.Count > 0) {
                    foreach (var i in memberModel)
                    {
                        string username = i.Mail.Split('@')[0];
                        i.EncryptedUserId = username;
                        foreach (var j in usersModel)
                        {
                            if (j.UserID == i.UserId)
                            {
                                j.Control = true;
                            }
                        }
                    }
                   
                    membersUsers.meetingMembers = memberModel;
                }
                membersUsers.MeetingName = meetingModel.Number.ToString() + " Sayısı " + _meetingsTypesService.GetMeetingType(meetingModel.DMTRId);
                membersUsers.MeetingRaportor = meetingModel.FirstName + " " + meetingModel.LastName;

                return Json(new SuccessDataResult<MembersUsers>(membersUsers));
            }
            else Json(new ErrorResult("Aradığınız kritere ait sonuç bulunamadı."));
            return Json(new ErrorResult("Aradığınız kritere ait sonuç bulunamadı."));
        }
        [HttpPost]
        public JsonResult MeetingInfoUpdatePost(AllMeetingInfo allMeetingInfo)
        {
            if (allMeetingInfo.MeetingID > 0)
            {
                if(_meetingsService.UpdateMeeting(allMeetingInfo))
                    return Json(new SuccessDataResult<int>(allMeetingInfo.MeetingID));
            }
            var id = _meetingsService.InsertMeeting(allMeetingInfo);
            if(id > 0)
                return Json(new SuccessDataResult<int>(id));
            return Json(false);
        }
        public JsonResult GetMeetingsInfo(string id)
        {
            AllMeetingInfo model = new AllMeetingInfo();
            model = _meetingsService.GetMeetingInfo(Int32.Parse(id));
            model.MeetingTypeName = _meetingsTypesService.GetMeetingType(model.DMTRId);
            DateTime aDate = model.Time;
            model.StringTime = aDate.ToString("dd/MM/yyyy HH:mm");
            model.topics= _topicsService.GetMeetingTopics(Int32.Parse(id));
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
        [HttpPost]
        public async Task<IActionResult> MeetingTempFileSavePost(TempTopicFiles tempTopicFiles)
        {
            string yuklemeYeri = "";
            if (HttpContext.Request.Form.Files.Count > 0)
            {
                var docPath = MyServerPath.MapPath("wwwroot/TempFiles");
                var file = HttpContext.Request.Form.Files[0];
                FileInfo dosyaBilgisi = new FileInfo(file.FileName);
                var ext = dosyaBilgisi.Extension.ToLower();
                
                string dosyaAdi = Guid.NewGuid().ToString() + dosyaBilgisi.Extension;
                yuklemeYeri = Path.Combine(docPath, dosyaAdi);
                using (Stream fileStream = new FileStream(yuklemeYeri, FileMode.Create))
                {
                    try
                    {
                        await file.CopyToAsync(fileStream);
                        return Json(new SuccessDataResult<string>(dosyaAdi, tempTopicFiles.fn));
                    }
                    catch (Exception ex) { return Json(new ErrorResult("Dosya kaydedilemedi.")); }
                }
            }
            return Json(new ErrorResult("Dosya seçilmedi."));
        }

        public JsonResult MeetingAllInfoSave(int Id, string data)
        {
            Topics topics=new Topics();
            TopicFiles topicFiles = new TopicFiles();
            List<int> topicsId = new List<int>();
            if (Id > 0 && data!=null)
            {
                
                topicsId= _topicsService.GetTopicId(Id);
                foreach(var i in topicsId)
                {
                    _meetingTopicFileService.DeleteTopicFile(i);
                }
                _topicsService.DeleteTopic(Id);

                topics.MeetingId = Id;
                List<string> results = new List<string>();
                List<string> topicFile = new List<string>();
                string[] pairs = data.Split(new string[] { "<-->" }, StringSplitOptions.None);
                string[] filteredPairs = pairs.Where(pair => !string.IsNullOrEmpty(pair)).ToArray();

                int num = 1;
                foreach (string pair in filteredPairs)
                {
                    string[] parts = pair.Split(new string[] { "<->" }, StringSplitOptions.None);
                    List<string> filteredParts = parts.Select((part, index) => new { Part = part, Index = index }).Where(part => !string.IsNullOrEmpty(part.Part) && part.Part != "write").Select(part => part.Part).ToList();
                    if (parts.Contains("del"))
                    {
                        int d = (Array.IndexOf(parts, "del"));
                        filteredParts = filteredParts.Select((part, index) => new { Part = part, Index = index }).Where(part => part.Part != "del" && part.Index != (Array.IndexOf(parts, "del")) && part.Index != (Array.IndexOf(parts, "del") + 1)).Select(part => part.Part).ToList();
                    }
                    if (filteredParts[1].Equals("0"))  // başlık ise
                    {
                        topics.TopicHeader = filteredParts[2];
                        topics.TopicText = null;
                    }
                    else {
                        if (!filteredParts[2].EndsWith(".pdf")) { topics.TopicText = filteredParts[2]; topics.TopicHeader = null; }
                        else topics.TopicText = null; 
                    }  // başlık değilse
                    topics.Number = num;
                    int topicId = _topicsService.InsertTopics(topics);
                    for (int i = 0; i < filteredParts.Count; i++)
                    {
                        if (filteredParts[i].EndsWith(".pdf"))
                        {
                            if (topicId > 0)
                            {
                                topicFiles.FilePath = filteredParts[i];
                                topicFiles.FileName = filteredParts[i + 1];
                                topicFiles.TopicId = topicId;
                                _meetingTopicFileService.InsertTopicFile(topicFiles);
                            }
                        }
                    }
                    num++;

                }
            }
            else if(Id>0 && data == null)
            {
                topicsId = _topicsService.GetTopicId(Id);
                foreach (var i in topicsId)
                {
                    _meetingTopicFileService.DeleteTopicFile(i);
                }
                _topicsService.DeleteTopic(Id);
            }
            return Json(new SuccessDataResult<int>(Id));
        }
        public JsonResult MeetingMemberInsert(int Id, string data)
        {
            MeetingMembers meetingMembers = new MeetingMembers();
            if (Id > 0 && data!=null)
            {
                _meetingsMembersService.DeleteMeetingMember(Id);
                string[] pairs = data.Split(new string[] { "<-->" }, StringSplitOptions.None);
                string[] filteredPairs = pairs.Where(pair => !string.IsNullOrEmpty(pair)).ToArray();
                List<string> listWithR = new List<string>();
                List<string> listWithoutR = new List<string>();
                if (filteredPairs.Length>1 && filteredPairs[1].Equals("R"))
                {
                    listWithR.Add(filteredPairs[0]);
                    _meetingsService.UpdateRaportor(Id, _usersService.GetUserId(listWithR[0]));
                    for (int i = 2; i < filteredPairs.Length; i++)
                    {

                        listWithoutR.Add(filteredPairs[i]);
                    }
                }
                else
                {
                    listWithR = null;
                    for (int i = 0; i < filteredPairs.Length; i++)
                    {

                        listWithoutR.Add(filteredPairs[i]);
                    }
                }
                
                 foreach (string pair in listWithoutR)
                    {

                        int userId = _usersService.GetUserId(pair);
                        meetingMembers.MeetingId = Id;

                        meetingMembers.UserId = userId;
                        meetingMembers.MemberTypeId = _memberTypesService.GetMemberTypeId("Üye");
                        meetingMembers.ProxiedUserId = null;
                        meetingMembers.SignStatus = 0;
                        _meetingsMembersService.InsertMeetingMember(meetingMembers);
                }

                //foreach (string pair in filteredPairs)
                //{

                //    int userId = _usersService.GetUserId(pair);
                //    meetingMembers.MeetingId = Id;

                //    meetingMembers.UserId = userId;
                //    meetingMembers.MemberTypeId = _memberTypesService.GetMemberTypeId("Üye");
                //    meetingMembers.ProxiedUserId = null;
                //    meetingMembers.SignStatus = 0;
                //    _meetingsMembersService.InsertMeetingMember(meetingMembers);

                //}
                return Json(new SuccessDataResult<int>(Id));
            }
            else if (Id > 0 && data == null)
            {
                _meetingsMembersService.DeleteMeetingMember(Id);
                return Json(new SuccessDataResult<int>(Id));
            }
            return Json(new ErrorResult("Üye listesi kayıt edilirken teknik bir sorun yaşandı."));
        }
        public JsonResult MeetingDelete(int id)
        {
            _meetingsMembersService.DeleteMeetingMember(id);
            if (_topicsService.GetMeetingTopics(id) != null)
            {
                foreach(var i in _topicsService.GetMeetingTopics(id))
                {
                    _meetingTopicFileService.DeleteTopicFile(i.TopicID);
                }
            }
            _topicsService.DeleteTopic(id);
            if (_meetingsService.DeleteMeeting(id))
            {
                return Json(new SuccessDataResult<bool>(true));
            }
            else return Json(new ErrorResult("İşlem gerçekleştirilemedi."));
        }
        public JsonResult MeetingReady(int id)
        {
            if (_meetingsService.UpdateMeetingStatus(id))
            {
                return Json(new SuccessDataResult<int>(id));
            }
            return Json(false);
        }
         
    }
}