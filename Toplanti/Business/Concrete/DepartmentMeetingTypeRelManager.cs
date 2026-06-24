using Business.Abstract;
using Business.Constants;
using Dapper;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class DepartmentMeetingTypeRelManager : IDepartmentMeetingTypeRelService
    {
        private ITYDbDal _tyDal;
        private Session _session;
        public DepartmentMeetingTypeRelManager(ITYDbDal tyDal)
        {
            _tyDal = tyDal;
            _session = new Session();
        }

        public DepartmentMeetingTypeRelInfo GetDepartmentMeetingTypeRelInfo(int dmtrId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@DMTRelID", dmtrId);
            return _tyDal.Get<DepartmentMeetingTypeRelInfo>(@"SELECT D.DepartmentName,M.MeetingTypeName,DE.DMTRelID FROM DepartmentMeetingTypeRel AS DE
                    LEFT OUTER JOIN Departments AS D ON DE.DepartmentId = DE.DepartmentId
                    LEFT OUTER JOIN MeetingTypes AS M ON DE.MeetingTypeId = M.MeetingTypeID WHERE DE.DMTRelID = @DMTRelID", parameters);
        }

        public List<DepartmentMeetingTypeRelInfo> GetDepartmentMeetingTypeRelInfos(int userId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            return _tyDal.GetList<DepartmentMeetingTypeRelInfo>(@"SELECT DMTR.DMTRelID,M.MeetingTypeName,D.DepartmentName FROM DepartmentMeetingTypeRel AS DMTR LEFT OUTER JOIN MeetingTypes AS M ON DMTR.MeetingTypeId = M.MeetingTypeID
             LEFT OUTER JOIN Departments AS D ON DMTR.DepartmentId = D.DepartmentID WHERE DMTR.DMTRelID NOT IN (SELECT DMTRId FROM Managers WHERE UserId=@UserId) AND DMTR.Status=1 AND D.Status=1 AND M.Status=1",parameters);
        }

        public int GetDMTRelID(int departmentId, int meetingTypeId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@departmentId", _session.SelectedRole.Manager.DepartmentId);
            parameters.Add("@meetingTypeId", _session.SelectedRole.Manager.MeetingTypeId);
            return _tyDal.Get<DepartmentMeetingTypeRel>("SELECT DMTRelID FROM DepartmentMeetingTypeRel WHERE DepartmentId=@DepartmentId AND MeetingTypeId=@MeetingTypeId", parameters).DMTRelID;
        }

        public bool InsertDepartmentMeetingTypeRel(DepartmentMeetingTypeRel departmentMeetingTypeRel)
        {
            return _tyDal.Add("INSERT INTO DepartmentMeetingTypeRel (DepartmentId,MeetingTypeId,Status) VALUES (@DepartmentId,@MeetingTypeId,@Status)", departmentMeetingTypeRel) >= 0;
        }

        public bool UpdateDepartmentMeetingTypeRel(DepartmentMeetingTypeRel departmentMeetingTypeRel)
        {
            return _tyDal.Update<DepartmentMeetingTypeRel>("UPDATE DepartmentMeetingTypeRel SET Status=@Status WHERE DMTRelID=@DMTRelID",departmentMeetingTypeRel)>=0;
        }
    }
}