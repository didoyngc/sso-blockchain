using Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Entities.Concrete
{
    public class MembersUsers: IEntity
    {
        public string MeetingName { get; set; }
        public string MeetingRaportor { get; set; }
        public List<Users> users { get; set; }
        public List<MeetingMembers> meetingMembers { get; set; }
    }
}
