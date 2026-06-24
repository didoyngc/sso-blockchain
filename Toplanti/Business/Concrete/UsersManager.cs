using Business.Abstract;
using Business.BusinessAspects.Autofac;
using Core.Utilities.Results;
using Dapper;
using DataAccess.Abstract;
using Entities.Concrete;
using System;
using System.Collections.Generic;
using System.Text;

namespace Business.Concrete
{
    public class UsersManager: IUsersService
    {
        private ITYDbDal _TyDal;

        public UsersManager(ITYDbDal tyDal)
        {
            _TyDal = tyDal;
        }
        
        public Users GetUserByMail(string mail)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@Mail", mail);
            var result = _TyDal.Get<Users>("SELECT * FROM Users WHERE Mail=@Mail", parameters);
            return result;
        }

        public Users GetUserInfo(int userId)
        {
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@UserID", userId);
            return userId == 0 ? new Users { UserID = 0, Status = true } : _TyDal.Get<Users>("SELECT * FROM Users WHERE UserID=@UserID",parameters);
        }

        public List<Users> PaddingGetAllUsersInfo(string searchText, int pageIndex, int pageSize)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@searchText", searchText);
            parameters.Add("@pageIndex", pageIndex);
            parameters.Add("@pageSize", pageSize);
            return _TyDal.GetAllProcedure<Users>("GetAllUsersInfoPaging", parameters);
        }
        [MuLogger("User_Insert", false)]
        public IResult InsertUser(Users users)
        {

            if(_TyDal.Add<Users>("insert into Users (Mail,FirstName,LastName,Tc,Unvan,Gsm,Phone,Status) values (@Mail,@FirstName,@LastName,@Tc,@Unvan,@Gsm,@Phone,@Status)", users) == 1)
            {
                return new SuccessResult("Kayıt Basarili");
            }
            else return new ErrorResult("İşlem Başarısız!");
        }
        [MuLogger("User_Update", false)]
        public IResult UpdateUserInfo(Users users)
        {
            if (_TyDal.Update<Users>("UPDATE Users SET Mail=@Mail, FirstName=@FirstName,LastName=@LastName,Unvan=@Unvan,Gsm=@Gsm,Status=@Status WHERE UserID=@UserID", users) == 1)
            {
                return new SuccessResult("Login Basarili");
            }
            else return new ErrorResult("İşlem Başarısız!");
        }

        public List<Users> GetAllUsers(string searchText)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@searchText", searchText);
            if (searchText.Equals("null")) { return _TyDal.GetList<Users>("SELECT * FROM Users"); }
            else { return _TyDal.GetList<Users>("SELECT * FROM Users WHERE FirstName LIKE '%'+@searchText+'%'", parameters); }
        }

        public int GetUserId(string mail)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mail", mail);
            return _TyDal.Get<Users>("SELECT UserID FROM Users WHERE Mail LIKE '%'+@Mail+'%'", parameters).UserID;
        }

        public int CheckMail(string mail)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mail", mail);
            return _TyDal.GetCount("SELECT COUNT(*) FROM Users WHERE Mail=@Mail", parameters);
        }

        public int GetUserIdWithMail(string mail)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mail", mail);
            var user = _TyDal.Get<Users>("SELECT UserID FROM Users WHERE Mail=@Mail", parameters);
            if (user == null) return 0;
            else return user.UserID;
        }

        public string GetFirstName(string mail)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mail", mail);
            return _TyDal.Get<UserRoles>("SELECT FirstName FROM Users WHERE Mail=@Mail", parameters).FirstName;
        }
        public string GetLastName(string mail)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@Mail", mail);
            return _TyDal.Get<UserRoles>("SELECT LastName FROM Users WHERE Mail=@Mail", parameters).LastName;
        }
    }
}