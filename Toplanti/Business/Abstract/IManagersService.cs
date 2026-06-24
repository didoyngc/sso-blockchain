using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface IManagersService
    {
        List<ManagerData> GetActiveManagers(int userId);
        List<ManagersInfo> GetManagersList(int dmtrId);
        List<ManagersInfo> GetUserManagerInfos(int userId);
        ManagersInfo GetUserManagerInfo(int managerId);
        bool UserManagerInfoUpdate(ManagersInfo managersInfo);
        bool UserManagerInfoInsert(int UserId, int DMTRelID, bool Status);
    }
}
