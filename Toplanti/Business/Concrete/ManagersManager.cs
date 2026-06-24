using Business.Abstract;
using Dapper;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class ManagersManager : IManagersService
    {
        private ITYDbDal _tyDal;
        public ManagersManager(ITYDbDal tyDal)
        {
            _tyDal = tyDal;
        }
        public List<ManagerData> GetActiveManagers(int userId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            return _tyDal.GetList<ManagerData>(@"SELECT MA.*, DMTR.DepartmentId, D.DepartmentName, DMTR.MeetingTypeId, MT.MeetingTypeName, MT.IsUnitary FROM Managers as MA LEFT OUTER JOIN DepartmentMeetingTypeRel AS DMTR ON MA.DMTRId = DMTR.DMTRelID
                LEFT OUTER JOIN Departments AS D ON DMTR.DepartmentId = D.DepartmentID
                LEFT OUTER JOIN MeetingTypes AS MT ON DMTR.MeetingTypeId = MT.MeetingTypeID WHERE UserId = @UserId AND MA.Status=1", parameters);
        }

        public List<ManagersInfo> GetManagersList(int dmtrId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@DMTRId", dmtrId);
            return _tyDal.GetList<ManagersInfo>("SELECT *, U.FirstName,U.LastName,U.Mail,DE.DepartmentName FROM Managers AS M LEFT OUTER JOIN Users AS U ON U.UserID=M.UserId LEFT OUTER JOIN DepartmentMeetingTypeRel AS DMTR ON DMTR.DMTRelID=M.DMTRId LEFT OUTER JOIN Departments AS DE ON DE.DepartmentID = DMTR.DepartmentId WHERE M.DMTRId=@DMTRId", parameters);
        }

        public ManagersInfo GetUserManagerInfo(int managerId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@ManagerID", managerId);
            return _tyDal.Get<ManagersInfo>(@"SELECT MA.*,D.DepartmentName,M.MeetingTypeName,U.FirstName,U.LastName FROM Managers AS MA
            LEFT OUTER JOIN Users AS U ON U.UserID=MA.UserId
            LEFT OUTER JOIN DepartmentMeetingTypeRel AS DMTR ON MA.DMTRId = DMTR.DMTRelID
            LEFT OUTER JOIN MeetingTypes AS M ON DMTR.MeetingTypeId = M.MeetingTypeID
            LEFT OUTER JOIN Departments AS D ON DMTR.DepartmentId = D.DepartmentID WHERE MA.ManagerID = @ManagerID", parameters);
        }

        public List<ManagersInfo> GetUserManagerInfos(int userId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            return _tyDal.GetList<ManagersInfo>(@"SELECT MA.*,D.DepartmentName,M.MeetingTypeName,U.FirstName,U.LastName FROM Managers AS MA
            LEFT OUTER JOIN Users AS U ON U.UserID=MA.UserId
            LEFT OUTER JOIN DepartmentMeetingTypeRel AS DMTR ON MA.DMTRId = DMTR.DMTRelID
            LEFT OUTER JOIN MeetingTypes AS M ON DMTR.MeetingTypeId = M.MeetingTypeID
            LEFT OUTER JOIN Departments AS D ON DMTR.DepartmentId = D.DepartmentID WHERE MA.UserId = @UserId ORDER BY MA.Status DESC", parameters);
        }

        public bool UserManagerInfoInsert(int UserId, int DMTRelID, bool Status)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserId", UserId);
            parameters.Add("@DMTRId", DMTRelID);
            parameters.Add("@Status", Status);
            return _tyDal.Add("INSERT INTO Managers (UserId,DMTRId,Status) VALUES (@UserId,@DMTRId,@Status)", parameters) >= 0;
        }

        public bool UserManagerInfoUpdate(ManagersInfo managersInfo)
        {
            return _tyDal.Update<ManagersInfo>("UPDATE Managers SET Status=@Status WHERE ManagerID=@ManagerID", managersInfo)>=0;
        }
    }
}