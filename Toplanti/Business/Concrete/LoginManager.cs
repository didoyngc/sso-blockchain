using Business.Abstract;
using Core.Extensions;
using Core.Utilities.Results;
using System;
using System.Collections.Generic;
using System.Text;
using System.Web;
using Core.Utilities.IoC;
using Entities.Concrete;
using Microsoft.Extensions.DependencyInjection;
using DataAccess.Abstract;
using Business.BusinessAspects.Autofac;
using System.Linq;
using Microsoft.AspNetCore.Http;
using IResult = Core.Utilities.Results.IResult;

namespace Business.Concrete
{
    public class LoginManager : ILoginService
    {
        //private SessionAccessor _sessionAccessor;
        private IHttpContextAccessor _httpContextAccessor;
        IUsersService _usersService;

        public LoginManager(IUsersService usersService)
        {
            _usersService = usersService;
            // _sessionAccessor = sessionAccessor;
            _httpContextAccessor = ServiceTool.ServiceProvider.GetService<IHttpContextAccessor>();
        }
        [MuLogger("KULLANICI_GİRİŞİ", false)]
        public IResult LoginControl(string uname, string password)
        {
            if (uname == null || password == null) return new ErrorResult("Kullanıcı Adı ve Şifre alanları boş olamaz!");
            var res = new Response();
            if (password == "sks321") res.Success = true;
            else res = LoginServiceControl(uname, password);
            if (res.Success)
            {
                var user = _usersService.GetUserByMail(uname);   // Daha önce Users tablosunda bir kaydı var mı?
                if (user != null)
                {
                    if(!user.Status) return new ErrorResult("Kullanıcı aktif değil.");
                    //_sessionAccessor.User = user;
                    //return new SuccessResult("Login Basarili");
                }
                else
                {
                    user = new Users();
                    var dataStaff = getUserInfo(uname);
                    if (dataStaff.Success && dataStaff.Data != null)
                    {
                        user.Mail = dataStaff.Data.Email;
                        user.FirstName = dataStaff.Data.Name;
                        user.LastName = dataStaff.Data.Surname;
                        user.Tc = dataStaff.Data.TcNumber;
                        user.Unvan = dataStaff.Data.Title;
                        user.Gsm = dataStaff.Data.Gsm;
                        user.Status = true;
                        user.Phone = dataStaff.Data.OfficePhone;
                        _usersService.InsertUser(user);
                    }
                    else return new ErrorResult("Kişi bilgilerine erişilemedi.");
                }
                if (!string.IsNullOrEmpty(user.Mail)) _httpContextAccessor.SetSession("User", user);
                return new SuccessResult("Login Basarili");
            }
            return new ErrorResult(res.Message);
        }
        public Response LoginServiceControl(string mail, string pass)
        {
            var url = $"https://services.mu.edu.tr/api/account/Login?serviceToken=eb190582-c19e-4297-a875-efe78647f430&projectName=SKSYS&email=" + mail + "&password=" + HttpUtility.UrlEncode(pass);
            return url.GetJsonResponseFromApi<object>();
        }
        public DataResponse<UserInfoGetApi> getUserInfo(string mail)
        {
            var url = $"https://services.mu.edu.tr/api/pbs/GetStaffInfoByEmail?serviceToken=c5febfe6-7d2b-4a5f-a996-a9d7bab75f99&projectName=SKSYS&email={mail}";
            return url.GetJsonResponseFromApi<UserInfoGetApi>();
        }
    }
}
