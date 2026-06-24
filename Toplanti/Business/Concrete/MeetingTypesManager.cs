using Business.Abstract;
using Dapper;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class MeetingTypesManager: IMeetingTypesService
    {
        private ITYDbDal _tyDal;
        public MeetingTypesManager(ITYDbDal tyDal)
        {
            _tyDal = tyDal;
        }

        public List<MeetingTypes> GetAllMeetingType()
        {
            return _tyDal.GetList<MeetingTypes>("SELECT * FROM MeetingTypes");
        }

        public string GetMeetingType(int dMTRelId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@DMTRelID", dMTRelId);
            return _tyDal.Get<MeetingTypes>("SELECT * FROM MeetingTypes WHERE MeetingTypeID=(SELECT MeetingTypeId FROM DepartmentMeetingTypeRel WHERE DMTRelID=@DMTRelID)", parameters).MeetingTypeName;
        }

        public MeetingTypes GetMeetingTypes(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@MeetingTypeID", id);
            return id==0 ? new MeetingTypes { MeetingTypeID=0, Status=true } : _tyDal.Get<MeetingTypes>("SELECT * FROM MeetingTypes WHERE MeetingTypeID=@MeetingTypeID", parameters);
        }

        public List<MeetingTypes> GetNotMeetingType(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@DepartmentId", id);
            return _tyDal.GetList<MeetingTypes>("SELECT * FROM MeetingTypes WHERE NOT MeetingTypeID IN(SELECT MeetingTypeId FROM DepartmentMeetingTypeRel WHERE DepartmentId=@DepartmentId)", parameters);
        }

        public bool InsertMeetingTypes(MeetingTypes meetingTypes)
        {
            return _tyDal.Add("INSERT INTO MeetingTypes (MeetingTypeName, IsUnitary)VALUES(@MeetingTypeName,@IsUnitary)", meetingTypes) >= 0;
        }

        public List<MeetingTypes> PagingAllMeetingTypeInfo(string searchText, int pageIndex, int pageSize)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@searchText", searchText);
            parameters.Add("@pageIndex", pageIndex);
            parameters.Add("@pageSize", pageSize);
            return _tyDal.GetAllProcedure<MeetingTypes>("GetAllMeetingTypeInfoPaging", parameters);
        }

        public bool UpdateMeetingTypes(MeetingTypes meetingTypes)
        {
            return _tyDal.Update("UPDATE MeetingTypes SET MeetingTypeName=@MeetingTypeName, IsUnitary=@IsUnitary, Status=@Status WHERE MeetingTypeID=@MeetingTypeID", meetingTypes)>=0;
        }
    }
}
