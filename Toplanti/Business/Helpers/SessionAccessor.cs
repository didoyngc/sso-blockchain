using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;
using Core.Extensions;
using Microsoft.AspNetCore.Http;

namespace Business.Helpers
{
    public class SessionAccessor
    {
        private IHttpContextAccessor _httpContextAccessor;
        public SessionAccessor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }
        public void Clear()
        {
            User = null;
            //SelectedRole = null;
            //UserRoles = null;
            //Menus = null;
        }
        public Users User
        {
            get
            {
                return _httpContextAccessor.GetSession<Users>("User");
            }
            set
            {
                _httpContextAccessor.SetSession("User", value);
            }
        }
        //public List<UserRoles> UserRoles
        //{
        //    get
        //    {
        //        return _httpContextAccessor.GetSession<List<UserRoles>>("UserRoles");
        //    }
        //    set
        //    {
        //        _httpContextAccessor.SetSession("UserRoles", value);
        //    }
        //}
        //public UserRoles SelectedRole
        //{
        //    get
        //    {
        //        return _httpContextAccessor.GetSession<UserRoles>("SelectedRole");
        //    }
        //    set
        //    {
        //        _httpContextAccessor.SetSession("SelectedRole", value);
        //    }
        //}
        //public List<Menus> Menus
        //{
        //    get
        //    {
        //        return _httpContextAccessor.GetSession<List<Menus>>("Menus");
        //    }
        //    set
        //    {
        //        _httpContextAccessor.SetSession("Menus", value);
        //    }
        //}
    }
}
