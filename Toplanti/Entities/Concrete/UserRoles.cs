using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class UserRoles: IEntity
    {
        public Guid UserRoleId { get; set; }
        public int UserRoleTypeId { get; set; }
        public string RoleName { get; set; }
        public string RoleClassColor { get; set; }
        public ManagerData Manager { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
    }
}
