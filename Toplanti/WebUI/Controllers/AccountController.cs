using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Business.Abstract;
using Business.Constants;
using Core.Utilities.Results;
using Entities.Concrete;
using IdentityModel;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WebUI.Helpers;
using WebUI.Models;

namespace WebUI.Controllers
{
    public class AccountController : Controller
    {
        private ILoginService _loginService;
        private IMenusService _menusService;
        private IManagersService _managersService;
        private IMeetingsService _meetingsService;
        private IMeetingMembersService _meetingMembersService;
        private Session _session;
        private IUsersService _usersService;
        public AccountController(ILoginService loginService, IMenusService menusService, IManagersService managersService, IMeetingsService meetingsService, IMeetingMembersService meetingMembersService, IUsersService usersService)
        {
            _loginService = loginService;
            _menusService = menusService;
            _managersService = managersService;
            _session = new Session();
            _meetingsService = meetingsService;
            _meetingMembersService = meetingMembersService;
            _usersService = usersService;
        }
        public IActionResult Login()
        {
            if (_session.User == null)
                return View();
            return RedirectToAction("SelectAccount", "Account");
        }
        [HttpPost]
        public IActionResult Login(LoginModel model)
        {
            var res =_loginService.LoginControl(model.UserMail, model.Password);
            if (res.Success) return RedirectToAction("SelectAccount", "Account");
            TempData["ErrorMessage"]= res.Message;
            return View();
        }
        //public IActionResult Logout()
        //{
        //    _session.Clear();
        //    return RedirectToAction("Login", "Account");
        //}
        public async Task<IActionResult> Logout()
        {

            await HttpContext.SignOutAsync("Cookies");
            await HttpContext.SignOutAsync("oidc");

            // Get the post-logout redirect URI to return to after logout
            var identityServerLogoutUrl = "http://your-identity-server-url/connect/endsession";

            // Optionally, get the access token if needed (you are setting it to empty in the session)
            var accessToken = await HttpContext.GetTokenAsync("access_token");
            HttpContext.Session.SetString("AccessToken", ""); // Clear the session for access token

            // Redirect to the IdentityServer's end session endpoint (this will handle redirecting back to the login page)
            return Redirect($"http://localhost:5295/connect/endsession");
          
        }

        //[MuAuthorize()]
        [Authorize]
        public async Task<IActionResult> SelectAccount()
        {
            //var user = _session.User;
            var email = "";
            if (User.Identity.IsAuthenticated)
            
            {
                //    email = User.FindFirst(ClaimTypes.Email)?.Value 
                //?? User.FindFirst("email")?.Value;
                 email = User?.FindFirst(JwtClaimTypes.Email)?.Value
          ?? User?.FindFirst(ClaimTypes.Email)?.Value
          ?? User?.FindFirst("email")?.Value;
            }
            List<UserRoles> userRoles = new List<UserRoles>();
            int userId = _usersService.GetUserId(email);
            ViewBag.FirstName=_usersService.GetFirstName(email);
            ViewBag.LastName = _usersService.GetLastName(email);
            var managers = _managersService.GetActiveManagers(userId);
            if (managers.Any()) {
                foreach (var manager in managers) {
                    var role = new UserRoles { UserRoleId = Guid.NewGuid(), UserRoleTypeId = 2, RoleName = "Toplantı Yöneticisi", RoleClassColor = "#217cd5" };
                    role.Manager = manager;
                    if (manager.DMTRId == null) //Sistem Yöneticisi
                    {
                        role.UserRoleTypeId = 1;
                        role.RoleName = "Sistem Yöneticisi";
                        role.RoleClassColor = "#cb7017";
                    }
                    userRoles.Add(role);
                }
            }
            if (_meetingMembersService.IsUserMember(userId))
            { // Toplantı Üyesi
                userRoles.Add(new UserRoles { UserRoleId = Guid.NewGuid(), UserRoleTypeId = 3, RoleName = "Toplantı Üyesi", RoleClassColor = "#7c0f32", Manager = new ManagerData() });
            }
            if (_meetingsService.IsUserReporter(userId))
            { // Toplantı Üyesi
                userRoles.Add(new UserRoles { UserRoleId = Guid.NewGuid(), UserRoleTypeId = 4, RoleName = "Raportör", RoleClassColor = "#139487", Manager = new ManagerData() });
            }
            userRoles = userRoles.OrderByDescending(p => p.UserRoleTypeId).ThenBy(p => p.Manager.DepartmentName).ToList();
            _session.UserRoles = userRoles;
            if (userRoles.Count == 1)
            {
                return Redirect(SelectAccountMethod(userRoles.FirstOrDefault().UserRoleId).Message);
            }
            return View(userRoles);
        }
        //[MuAuthorize()]
        public JsonResult Select(string id)
        {
            return new JsonResult(SelectAccountMethod(new Guid(id)));
        }
        public Result SelectAccountMethod(Guid guid)
        {
            var userRoles = _session.UserRoles;
            var selectedRole = userRoles.Where(p => p.UserRoleId == guid).SingleOrDefault();
            if (selectedRole == null) return new ErrorResult("Seçtiğiniz hesaba yetkiniz bulunamadı. Hatanın devamı halinde teknik destek alınız.");
            _session.SelectedRole = selectedRole;
            _session.Menus = _menusService.GetMenuList();
            return new SuccessResult(Methods.GetIntroPage(selectedRole.UserRoleTypeId));
        }
    }
}