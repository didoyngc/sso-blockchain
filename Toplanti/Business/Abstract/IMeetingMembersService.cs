using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface IMeetingMembersService
    {
        bool IsUserMember(int userId);
        List<MeetingMembers> GetUserId(int userId);
        List<MeetingMembers> GetMeetingMembers(int meetingId);
        bool InsertMeetingMember(MeetingMembers meetingMembers);
        bool DeleteMeetingMember(int meetingId);
        List<AllMeetingInfo> PagingAllMemberMeetingsInfo(string searchText);
    }
}