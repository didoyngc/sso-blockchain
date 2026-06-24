using Business.Abstract;
using Business.Constants;
using Dapper;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Concrete
{
    public class DefaultMeetingTypeMembersManager: IDefaultMeetingTypeMembersService
    {
        private ITYDbDal _tyDal;
        private Session _session;
        private IDepartmentMeetingTypeRelService _departmentMeetingTypeRelService;
        private IMemberTypesService _memberTypesService;
        public DefaultMeetingTypeMembersManager(ITYDbDal tyDal, IDepartmentMeetingTypeRelService departmentMeetingTypeRelService, IMeetingTypesService meetingTypesService, IMemberTypesService memberTypesService)
        {
            _tyDal = tyDal;
            _session = new Session();
            _departmentMeetingTypeRelService = departmentMeetingTypeRelService;
            _memberTypesService = memberTypesService;
        }

        public int CheckUser(int userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@UserId", userId);
            return _tyDal.GetCount("SELECT COUNT(*) FROM DefaultMeetingTypeMembers WHERE UserId=@UserId", parameters);
        }
        public List<DefaultMeetingTypeMembers> GetDefaultMeetingTypeMembers()
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@DMTRId", _departmentMeetingTypeRelService.GetDMTRelID(_session.SelectedRole.Manager.DepartmentId, _session.SelectedRole.Manager.MeetingTypeId));
            return _tyDal.GetList<DefaultMeetingTypeMembers>("SELECT * FROM DefaultMeetingTypeMembers AS D LEFT OUTER JOIN Users AS U ON U.UserID=D.UserId WHERE DMTRId=@DMTRId", parameters);
        }

        public List<DefaultMeetingTypeMembers> GetDMTMembers()
        {
            return _tyDal.GetList<DefaultMeetingTypeMembers>("SELECT DMTR.DMTRelID AS DMTRId,M.MeetingTypeName,D.DepartmentName FROM DepartmentMeetingTypeRel AS DMTR LEFT OUTER JOIN MeetingTypes AS M ON DMTR.MeetingTypeId = M.MeetingTypeId LEFT OUTER JOIN Departments AS D ON DMTR.DepartmentId = D.DepartmentID");
        }

        public bool InsertDefaultMember(int userId)
        {
            DefaultMeetingTypeMembers defaultMeetingTypeMembers=new DefaultMeetingTypeMembers();
            defaultMeetingTypeMembers.DMTRId = _departmentMeetingTypeRelService.GetDMTRelID(_session.SelectedRole.Manager.DepartmentId, _session.SelectedRole.Manager.MeetingTypeId);
            defaultMeetingTypeMembers.UserId = userId;
            defaultMeetingTypeMembers.MemberTypeId = _memberTypesService.GetMemberTypeId("Üye");
            return _tyDal.Add<DefaultMeetingTypeMembers>("INSERT INTO DefaultMeetingTypeMembers (DMTRId,UserId,MemberTypeId) VALUES (@DMTRId,@UserId,2)", defaultMeetingTypeMembers) >=0;

        }

        public List<Users> PagingAllDefaultMembersInfo(string searchText, int pageIndex, int pageSize)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@searchText", searchText);
            parameters.Add("@pageIndex", pageIndex);
            parameters.Add("@pageSize", pageSize);
            parameters.Add("@DMTRId", _departmentMeetingTypeRelService.GetDMTRelID(_session.SelectedRole.Manager.DepartmentId, _session.SelectedRole.Manager.MeetingTypeId));
            return _tyDal.GetAllProcedure<Users>("GetDefaultMembersPaging", parameters);
        }
    }
}
