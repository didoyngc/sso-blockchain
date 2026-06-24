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
    public class MeetingMembersManager: IMeetingMembersService
    {
        private ITYDbDal _tyDal;
        private Session _session;
        public MeetingMembersManager(ITYDbDal tyDal)
        {
            _tyDal = tyDal;
            _session = new Session();
        }
        public bool IsUserMember(int userId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            return _tyDal.GetCount("SELECT COUNT(MemberID) FROM MeetingMembers WHERE UserId=@UserId OR ProxiedUserId=@UserId", parameters) > 0;
        }
        public List<MeetingMembers> GetUserId(int userId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            return _tyDal.GetList<MeetingMembers>("SELECT MM.UserId,D.DepartmentName,MT.MeetingTypeName,MM.MeetingId FROM MeetingMembers as MM LEFT OUTER JOIN Meetings AS M ON MM.MeetingId = M.MeetingID LEFT OUTER JOIN DepartmentMeetingTypeRel AS DMTR ON M.DMTRId = DMTR.DMTRelID LEFT OUTER JOIN Departments AS D ON DMTR.DepartmentId = D.DepartmentID LEFT OUTER JOIN MeetingTypes AS MT ON DMTR.MeetingTypeId = MT.MeetingTypeID WHERE MM.UserId = @UserId", parameters);
        }

        public List<MeetingMembers> GetMeetingMembers(int meetingId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@MeetingId", meetingId);
            return _tyDal.GetList<MeetingMembers>("SELECT * FROM MeetingMembers AS M LEFT OUTER JOIN Users AS U ON U.UserID=M.UserId WHERE MeetingId=@MeetingId", parameters);
        }

        public bool InsertMeetingMember(MeetingMembers meetingMembers)
        {
            return _tyDal.Add<MeetingMembers>("INSERT INTO MeetingMembers (MeetingId,UserId,MemberTypeId,ProxiedUserId,SignStatus) VALUES (@MeetingId,@UserId,@MemberTypeId,@ProxiedUserId,@SignStatus)", meetingMembers)>= 0;
        }

        public bool DeleteMeetingMember(int meetingId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@MeetingId", meetingId);
            return _tyDal.Delete<MeetingMembers>("DELETE FROM MeetingMembers WHERE MeetingId=@MeetingId",parameters)>=0;
        }

        public List<AllMeetingInfo> PagingAllMemberMeetingsInfo(string searchText)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@searchText", searchText);
            parameters.Add("@userId", _session.User.UserID);
            parameters.Add("@proxiedUserId", _session.User.UserID);
            return _tyDal.GetAllProcedure<AllMeetingInfo>("MemberMeetingsInfo", parameters);
        }
    }
}