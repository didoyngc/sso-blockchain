using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Entities.Concrete;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using Core.Extensions;
using WebUI.Models;

namespace WebUI.ViewComponents
{
    public class TopRightViewComponent:ViewComponent
    {
        public ViewViewComponentResult Invoke()
        {
            var user = HttpContext.GetSession<Users>("User");
            return View("TopRight",user);
        }
    }
}
