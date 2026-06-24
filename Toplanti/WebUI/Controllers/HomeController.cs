using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Threading.Tasks;
using Business.Abstract;
using Business.Helpers;
using Entities.Concrete;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using WebUI.Helpers;
using WebUI.Models;

namespace WebUI.Controllers
{
    //[MuAuthorize]
    [Authorize]
    public class HomeController : Controller
    {
        private IUsersService _userService;
        private SessionAccessor _session;
        public HomeController(IUsersService userService, SessionAccessor session)
        {
            _userService = userService;
            _session = session;
        }

        public IActionResult Index()
        {
            Users user = new Users();
            //var res = _userService.Test(user);
            user.FirstName = "deneme";
            user.LastName = "deneme";
            return View();
        }
        public IActionResult Introduction()
        {
            return View();
        }
    }
}
