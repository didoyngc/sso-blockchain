using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Castle.Core.Internal;
using Core.Extensions;
using Entities.Concrete;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace WebUI.Helpers
{
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true, Inherited = true)]
    public sealed class MuAuthorizeAttribute : ActionFilterAttribute
    {
        private readonly string[] _roles;
        public MuAuthorizeAttribute()
        {
            _roles = new string[0];
        }
        public MuAuthorizeAttribute(params string[] roles)
        {
            _roles = roles;
        }

        public override void OnActionExecuting(ActionExecutingContext context)
        {
            if (_roles.Contains("Anonymous"))
            {
                context.HttpContext.Response.Headers.Clear();
                return;
            }
            var user = context.GetSession<Users>("User"); // sessiondan kullanıcıyı çekiyoruz
            if (user == null || user.Mail.IsNullOrEmpty())
            {
                //var returnUrl = $"{context.HttpContext.Request.Path}{context.HttpContext.Request.QueryString.Value}";
                context.Result = SendToLoginPage(context); //?returnUrl={returnUrl}
                return;
            }

            if (_roles.Length == 0) return;
            var assignedRoles = new List<string> {"Manager"}; //kullanıcının rolleri çekilecek
            if (_roles.Any(role => assignedRoles.Contains(role))) return;
            
            context.Result = SendToLoginPage(context);
        }
        private IActionResult SendToLoginPage(ActionExecutingContext context)
        {
            if (context.HttpContext.Request.Headers["X-Requested-With"] == "XMLHttpRequest") return new JsonResult("closedSession");
            return new RedirectResult($"/Account/Login");
        }
    }
}
