using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Drawing.Printing;
using System.Text;

namespace Business.Abstract
{
    public interface IMeetingsService
    {
        bool IsUserReporter(int userId);
        List<Meetings> GetReporterUserId(int reporterUserId);
        List<AllMeetingInfo> PagingAllMeetingsInfo(string searchText);
        int InsertMeeting(AllMeetingInfo allMeetingInfo);
        AllMeetingInfo GetMeetingInfo(int meetingId);
        bool UpdateMeeting(AllMeetingInfo allMeetingInfo);
        Meetings GetDmtrIdNumber(int meetingId);
        bool UpdateRaportor(int meetingId,int reporterUserId);
        bool DeleteMeeting(int meetingId);
        bool UpdateMeetingStatus(int meetingId);
    }
}
