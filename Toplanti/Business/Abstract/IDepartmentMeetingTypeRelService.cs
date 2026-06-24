using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface IDepartmentMeetingTypeRelService
    {
        bool InsertDepartmentMeetingTypeRel(DepartmentMeetingTypeRel departmentMeetingTypeRel);
        bool UpdateDepartmentMeetingTypeRel(DepartmentMeetingTypeRel departmentMeetingTypeRel);
        List<DepartmentMeetingTypeRelInfo> GetDepartmentMeetingTypeRelInfos(int userId);
        DepartmentMeetingTypeRelInfo GetDepartmentMeetingTypeRelInfo(int dmtrId);
        int GetDMTRelID(int departmentId,int meetingTypeId);

    }
}
