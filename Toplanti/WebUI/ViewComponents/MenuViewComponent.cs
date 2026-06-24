using Business.Abstract;
using Core.Utilities.IoC;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ViewComponents;
using System.Collections.Generic;
using WebUI.Models;
using Microsoft.Extensions.DependencyInjection;
using Entities.Concrete;
using Core.Extensions;
using Business.Constants;

namespace WebUI.ViewComponents
{
    public class MenuViewComponent : ViewComponent
    {
        private Session _session = new Session();
        public ViewViewComponentResult Invoke()
        {
            var menus = _session.Menus;
            return View("Menu", menus);
        }
    }
}