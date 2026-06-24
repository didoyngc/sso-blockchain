using Business.Helpers;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using WebUI.Helpers;

namespace WebUI.Controllers
{
    //[MuAuthorize()]
    public class SystemManagerController : Controller
    {
        private SessionAccessor _session;
        public SystemManagerController(SessionAccessor session)
        {
            _session = session;
        }
        public IActionResult Index()
        {
            return View();
        }
    }
}
