using Business.Abstract;
using Microsoft.AspNetCore.Mvc;
using System;
using Entities.Concrete;
using System.Collections.Generic;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Linq;
using Core.Utilities.Results;
using WebUI.Helpers;
using Core.Extensions;
using System.Text;
using System.Web;
using Core.Utilities.IoC;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using DataAccess.Abstract;
using Business.BusinessAspects.Autofac;
using Business.Helpers;
using Business.Constants;

namespace WebUI.Controllers
{
    public class UserAuthorizationController : Controller
    {
        private Session _session;
        private IUsersService _usersService;
        private IManagersService _managersService;
        private IDepartmentMeetingTypeRelService _departmentMeetingTypeRelService;
        private IMeetingMembersService _meetMembersService;
        private IMemberTypesService _memberTypesService;
        private IDefaultMeetingTypeMembersService _defaultMeetingTypeMembersService;
        public UserAuthorizationController(IUsersService usersService, IManagersService managersService, IDepartmentMeetingTypeRelService departmentMeetingTypeRelService, IMeetingMembersService meetMembersService, IMemberTypesService memberTypesService, IDefaultMeetingTypeMembersService defaultMeetingTypeMembersService)
        {
            _session = new Session();
            _usersService = usersService;
            _managersService = managersService;
            _departmentMeetingTypeRelService = departmentMeetingTypeRelService;
            _meetMembersService = meetMembersService;
            _memberTypesService = memberTypesService;
            _defaultMeetingTypeMembersService = defaultMeetingTypeMembersService;
        }
        public IActionResult Index()
        {
            int userRoleId = _session.SelectedRole.UserRoleTypeId;
            ViewBag.userRoleId = userRoleId;
            return View();
        }
        public JsonResult PagingAllUsersInfo(string searchText, int pageIndex, int pageSize)
        {
            List<Users> model = new List<Users>();
            model = _usersService.PaddingGetAllUsersInfo(searchText == null ? "" : searchText, pageIndex, pageSize);
            if (model != null) { return Json(new SuccessDataResult<List<Users>>(model)); }
            else return Json(new ErrorResult("Aradığınız kritere ait sonuç bulunamadı."));
        }
        
        public ActionResult UserUpdate(int id)
        {
            return PartialView(_usersService.GetUserInfo(id));
        }
        [HttpPost]
        public ActionResult UserInfoUpdatePost(Users users)
        {
            if (users.UserID > 0)
            {
                _usersService.UpdateUserInfo(users);
                return RedirectToAction("Index", "UserAuthorization");
            }
            Users user = new Users();
            user.Mail = users.Mail;
            user.FirstName = users.FirstName;
            user.LastName = users.LastName;
            user.Tc = users.Tc;
            user.Unvan = users.Unvan;
            user.Gsm = users.Gsm;
            user.Status = users.Status;
            user.Phone = users.Phone;
            _usersService.InsertUser(user);
            return RedirectToAction("Index", "UserAuthorization");
            
        }
        public JsonResult FetchUserInfo(string eposta)
        {
            var dataStaff = getUserInfo(eposta);
            var user = new Users();
            if (dataStaff.Success && dataStaff.Data != null)
            {
                user.Mail = dataStaff.Data.Email;
                user.FirstName = dataStaff.Data.Name;
                user.LastName = dataStaff.Data.Surname;
                user.Tc = dataStaff.Data.TcNumber;
                user.Unvan = dataStaff.Data.Title;
                user.Gsm = dataStaff.Data.Gsm;
                user.Status = true;
                user.Phone = dataStaff.Data.OfficePhone;
                if (_usersService.GetUserIdWithMail(dataStaff.Data.Email)!=0) { user.UserID = _usersService.GetUserIdWithMail(dataStaff.Data.Email); }
                
                return Json(new SuccessDataResult<Users>(user)); 
            }
            else return Json(new ErrorResult("Kişi bilgilerine erişilemedi."));
        }
        public ActionResult GetMeetingManagerInfo(int id)
        {
            ViewBag.userId = id;
            ViewBag.ad = _usersService.GetUserInfo(id).FirstName;
            ViewBag.soyad = _usersService.GetUserInfo(id).LastName;
            var model = _managersService.GetUserManagerInfos(id);
            foreach(var i in model)
            {
                if (i.DMTRId == null)
                {
                    i.DepartmentName = "Sistem Yöneticisi";
                    i.MeetingTypeName = "-";
                }
            }
            return PartialView(model);          
        }
        public ActionResult UserManagerUpdate(int id)
        {
           return PartialView(_managersService.GetUserManagerInfo(id)); 
        }
        public ActionResult UserManagerInsert(int id)
        {
            ViewBag.userId = id;
            return PartialView(_departmentMeetingTypeRelService.GetDepartmentMeetingTypeRelInfos(id));
        }
        [HttpPost]
        public ActionResult UserManagerUpdatePost(ManagersInfo managersInfo)
        {
            _managersService.UserManagerInfoUpdate(managersInfo);
            return RedirectToAction("Index", "UserAuthorization");
        }
        [HttpPost]
        public ActionResult UserManagerInsertPost(int UserId,int DMTRelID,bool Status)
        {
            _managersService.UserManagerInfoInsert(UserId,DMTRelID, Status);
            return RedirectToAction("Index", "UserAuthorization");
        }
        public DataResponse<UserInfoGetApi> getUserInfo(string mail)
        {
            var url = $"https://services.mu.edu.tr/api/pbs/GetStaffInfoByEmail?serviceToken=c5febfe6-7d2b-4a5f-a996-a9d7bab75f99&projectName=SKSYS&email={mail}";
            return url.GetJsonResponseFromApi<UserInfoGetApi>();
        }
    }
}