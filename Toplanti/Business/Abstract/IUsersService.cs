using Core.Utilities.Results;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Abstract
{
    public interface IUsersService
    {
        Users GetUserByMail(string mail);
        IResult InsertUser(Users users);
        List<Users> PaddingGetAllUsersInfo(string searchText, int pageIndex, int pageSize);
        Users GetUserInfo(int userId);
        IResult UpdateUserInfo(Users users);
        List<Users> GetAllUsers(string searchText);
        int GetUserId(string mail);
        int CheckMail(string mail);
        int GetUserIdWithMail(string mail);
        string GetFirstName(string mail);
        string GetLastName(string mail);
    }
}
