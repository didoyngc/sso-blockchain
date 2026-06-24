using Business.Abstract;
using Business.Constants;
using Dapper;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Business.Concrete
{
    public class MenusManager:IMenusService
    {
        private ITYDbDal _tyDal;
        private Session _session;
        public MenusManager(ITYDbDal tyDal)
        {
            _tyDal = tyDal;
            _session = new Session();
        }

        public List<Menus> GetMenuList()
        {
            var parameters = new DynamicParameters();
            parameters.Add("@roleId", _session.SelectedRole.UserRoleTypeId);
            var menus = _tyDal.GetAllProcedure<Menus>("GetMenusByRoleId", parameters);
            return menus;
        }
    }
}
