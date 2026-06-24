using Business.Abstract;
using Business.Constants;
using Dapper;
using DataAccess.Abstract;
using Entities.Concrete;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;

namespace Business.Concrete
{
    public class MeetingsManager: IMeetingsService
    {
        private ITYDbDal _tyDal;
        private Session _session;
        private IDepartmentMeetingTypeRelService _departmentMeetingTypeRelService;
        public MeetingsManager(ITYDbDal tyDal, IDepartmentMeetingTypeRelService departmentMeetingTypeRel)
        {
            _tyDal = tyDal;
            _session = new Session();
            _departmentMeetingTypeRelService = departmentMeetingTypeRel;
        }
        public bool IsUserReporter(int userId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            return _tyDal.GetCount("SELECT COUNT(ReporterUserId) FROM Meetings WHERE ReporterUserId=@UserId", parameters) > 0;
        }
        public List<Meetings> GetReporterUserId(int reporterUserId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@ReporterUserId", reporterUserId);
            return _tyDal.GetList<Meetings>("SELECT * FROM Meetings WHERE ReporterUserId=@ReporterUserId", parameters);
        }

        public List<AllMeetingInfo> PagingAllMeetingsInfo(string searchText)
        {
            var parameters = new DynamicParameters();
            int dMTRId = _departmentMeetingTypeRelService.GetDMTRelID(_session.SelectedRole.Manager.DepartmentId, _session.SelectedRole.Manager.MeetingTypeId);
            parameters.Add("@searchText", searchText);
            parameters.Add("@dmtrId", dMTRId);
            return _tyDal.GetAllProcedure<AllMeetingInfo>("GetAllMeetingsInfoPaging", parameters);
        }

        public int InsertMeeting(AllMeetingInfo allMeetingInfo)
        {
            Meetings meetings = new Meetings();
            int dMTRId = _departmentMeetingTypeRelService.GetDMTRelID(_session.SelectedRole.Manager.DepartmentId, _session.SelectedRole.Manager.MeetingTypeId);
            meetings.DMTRId=dMTRId;
            meetings.Number = allMeetingInfo.Number;
            meetings.Location = allMeetingInfo.Location;
            meetings.Time = allMeetingInfo.Time;
            meetings.ConclusionsFilePath = null;
            meetings.ConclusionsFilePathUnsigned = null;
            meetings.Status = 0;
            return _tyDal.AddAndReturnId("INSERT INTO Meetings (DMTRId,Number,Location,Time,ReporterUserId,ConclusionsFilePath,ConclusionsFilePathUnsigned,Status) " +
                "VALUES (@DMTRId,@Number,@Location,@Time,null,@ConclusionsFilePath,@ConclusionsFilePathUnsigned,@Status)", meetings);
        }

        public AllMeetingInfo GetMeetingInfo(int meetingId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@MeetingID", meetingId);
            return meetingId == 0 ? new AllMeetingInfo { MeetingID = 0, Status = 0 } : _tyDal.Get<AllMeetingInfo>("SELECT * FROM Meetings AS M LEFT OUTER JOIN Users AS U ON U.UserID=M.ReporterUserId WHERE MeetingID=@MeetingID", parameters);
        }

        public bool UpdateMeeting(AllMeetingInfo allMeetingInfo)
        {
            return _tyDal.Update<AllMeetingInfo>("UPDATE Meetings SET Number=@Number,Location=@Location,Time=@Time WHERE MeetingID=@MeetingID", allMeetingInfo)>=0;
        }

        public Meetings GetDmtrIdNumber(int meetingId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@MeetingID", meetingId);
            return meetingId == 0 ? new Meetings { MeetingID = 0, Status = 0 } : _tyDal.Get<Meetings>("SELECT M.DMTRId,M.Number,U.FirstName,U.LastName FROM Meetings AS M LEFT OUTER JOIN Users AS U ON U.UserID=M.ReporterUserId WHERE MeetingID=@MeetingID", parameters);
        }

        public bool UpdateRaportor(int meetingId,int reporterUserId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@MeetingID", meetingId);
            parameters.Add("@ReporterUserId", reporterUserId);
            return _tyDal.Update("UPDATE Meetings SET ReporterUserId=@ReporterUserId WHERE MeetingID=@MeetingID", parameters) >= 0;
        }

        public bool DeleteMeeting(int meetingId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@MeetingID", meetingId);
            return _tyDal.Delete("DELETE FROM Meetings WHERE MeetingID=@MeetingID", parameters) >= 0;
        }

        public bool UpdateMeetingStatus(int meetingId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@MeetingID", meetingId);
            return _tyDal.Update<Meetings>("UPDATE Meetings SET Status=1 WHERE MeetingID=@MeetingID", parameters) >= 0;
        }
    }
} 