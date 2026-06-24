using Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Entities.Concrete
{
    public class MeetingMembers: IEntity
    {
        public int MemberID { get; set; }
        public int MeetingId { get; set; }
        public int UserId { get; set; }
        public int MemberTypeId { get; set; }
        public int? ProxiedUserId { get; set; }
        public int SignStatus { get; set; }
        public string DepartmentName { get; set; }
        public string MeetingTypeName { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Unvan { get; set; }
        public string MeetingName { get; set; }
        public string MeetingRaportor { get; set; }
        public List<MeetingNameRaportor> meetingNameRaportor { get; set; }
        public List<Users> users { get; set; }
        public string EncryptedUserId { get; set; }
        public string Mail { get; set; }
    }
}
