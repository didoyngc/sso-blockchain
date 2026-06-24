using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface IMemberTypesService
    {
        MemberTypes GetMemberTypes(int id);
        List<MemberTypes> PagingAllMemberTypesInfo(string searchText, int pageIndex, int pageSize);
        bool UpdateMemberTypes(MemberTypes memberTypes);
        bool InsertMemberTypes(MemberTypes memberTypes);
        int GetMemberTypeId(string memberType);
        List<MemberTypes> GetAllMemberTypes();
    }
}
