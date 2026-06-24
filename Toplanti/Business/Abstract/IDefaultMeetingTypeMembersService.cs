using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Business.Abstract
{
    public interface IDefaultMeetingTypeMembersService
    {
        List<DefaultMeetingTypeMembers> GetDefaultMeetingTypeMembers();
        List<DefaultMeetingTypeMembers> GetDMTMembers();
        List<Users> PagingAllDefaultMembersInfo(string searchText, int pageIndex, int pageSize);
        bool InsertDefaultMember(int userId);
        int CheckUser(int userId);
    }
}