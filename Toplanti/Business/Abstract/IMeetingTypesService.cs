using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface IMeetingTypesService
    {
        MeetingTypes GetMeetingTypes(int id);
        List<MeetingTypes> PagingAllMeetingTypeInfo(string searchText, int pageIndex, int pageSize);
        bool UpdateMeetingTypes(MeetingTypes meetingTypes);
        bool InsertMeetingTypes(MeetingTypes meetingTypes);
        List<MeetingTypes> GetAllMeetingType();
        List<MeetingTypes> GetNotMeetingType(int id);
        string GetMeetingType(int dMTRelId);
    }
}
