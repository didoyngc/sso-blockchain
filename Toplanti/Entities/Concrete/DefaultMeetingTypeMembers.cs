using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Concrete
{
    public class DefaultMeetingTypeMembers: IEntity
    {
        public int DMTMemberID { get; set; }
        public int DMTRId { get; set; }
        public int UserId { get; set; }
        public int MemberTypeId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Unvan { get; set; }
        public string MeetingTypeName { get; set; }
        public string DepartmentName { get; set; }
    }
}