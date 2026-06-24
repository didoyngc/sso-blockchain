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
    public class MeetingManagersController : Controller
    {
        private IManagersService _managersService;
        private IDepartmentMeetingTypeRelService _departmentMeetingTypeRelService;
        private IDefaultMeetingTypeMembersService _defaultMeetingTypeMembersService;
        private Session _session;
        private IUsersService _usersService;
        public MeetingManagersController(SessionAccessor session, IManagersService managersService, IDepartmentMeetingTypeRelService departmentMeetingTypeRelService, IDefaultMeetingTypeMembersService defaultMeetingTypeMembersService, IUsersService usersService)
        {
            _session = new Session();
            _managersService = managersService;
            _departmentMeetingTypeRelService = departmentMeetingTypeRelService;
            _defaultMeetingTypeMembersService = defaultMeetingTypeMembersService;
            _usersService = usersService;
        }
        public IActionResult Index()
        {
            int userRoleId = _session.SelectedRole.UserRoleTypeId;
            ViewBag.userRoleId=userRoleId;
            return View();
        }
        public IActionResult Users()
        {
            return View();
        }
        [HttpPost]
        public ActionResult UserMemberInfoPost(Users users)
        {
            Users user = new Users();
            if (users.UserID > 0)
            {
                    _usersService.UpdateUserInfo(users);
                    return Json(new SuccessResult("İşlem başarılı."));
            }
            else
            {
                if (_usersService.CheckMail(users.Mail) > 0) // user tablosunda kayıtlı ise 
                {
                    int userId = _usersService.GetUserIdWithMail(users.Mail);
                    if (_defaultMeetingTypeMembersService.CheckUser(userId) > 0)  // defaultmember da kayıtlı ise
                    {
                        return Json(new ErrorResult("Kayıtlı üyedir."));
                    }
                    else
                    {
                        _defaultMeetingTypeMembersService.InsertDefaultMember(userId);
                        return Json(new SuccessResult("İşlem başarılı."));
                    }
                }
                else
                {
                    user.Mail = users.Mail;
                    user.FirstName = users.FirstName;
                    user.LastName = users.LastName;
                    user.Tc = users.Tc;
                    user.Unvan = users.Unvan;
                    user.Gsm = users.Gsm;
                    user.Status = users.Status;
                    user.Phone = users.Phone;
                    if (_usersService.InsertUser(user).Success)
                    {
                        if (_usersService.GetUserIdWithMail(user.Mail) > 0)
                        {
                            int userId = _usersService.GetUserIdWithMail(users.Mail);
                            _defaultMeetingTypeMembersService.InsertDefaultMember(userId);
                            return Json(new SuccessResult("İşlem başarılı."));
                        }
                        else return Json(new ErrorResult("Kullanıcı bilgisi alınamadı."));

                    }
                    else return Json(new ErrorResult("Kullanıcı bilgisi kaydedilemedi."));
                }
                
               
            }

        }
        public JsonResult PagingAllDefaultMembersInfo(string searchText, int pageIndex, int pageSize)
        {
            List<Users> model = new List<Users>();
            model = _defaultMeetingTypeMembersService.PagingAllDefaultMembersInfo(searchText == null ? "" : searchText, pageIndex, pageSize);
            if (model != null) { return Json(new SuccessDataResult<List<Users>>(model)); }
            else return Json(new ErrorResult("Aradığınız kritere ait sonuç bulunamadı."));
        }
        public ActionResult ManagersList(int id)
        {
            ViewBag.departmentName = _departmentMeetingTypeRelService.GetDepartmentMeetingTypeRelInfo(id).DepartmentName;
            ViewBag.meetingTypeName = _departmentMeetingTypeRelService.GetDepartmentMeetingTypeRelInfo(id).MeetingTypeName;
            return PartialView(_managersService.GetManagersList(id));
        }
        public ActionResult UserUpdate(int id)
        {
            return Json(new ErrorResult("Aradığınız kritere ait sonuç bulunamadı.")); ;
        }
    }
}
