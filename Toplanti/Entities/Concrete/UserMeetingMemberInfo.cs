using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Concrete
{
    public class UserMeetingMemberInfo : IEntity
    {
        public Users users { get; set; }
        public List<MemberTypes> memberTypes { get; set; }
        public List<DefaultMeetingTypeMembers> departmentMeetingTypeRelInfo { get; set; }
    }
}
