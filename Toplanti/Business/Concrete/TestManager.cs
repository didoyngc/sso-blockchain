using System;
using System.Collections.Generic;
using System.Text;
using Business.Abstract;
using Business.BusinessAspects.Autofac;
using Core.Extensions;
using Core.Utilities.IoC;
using Core.Utilities.Results;
using Dapper;
using DataAccess.Abstract;
using Entities.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;

namespace Business.Concrete
{
    public class TestManager:ITestService
    {
        private ITYDbDal _testDbDal;
        private IHttpContextAccessor _httpContextAccessor;

        public TestManager(ITYDbDal testDbDal)
        {
            _testDbDal = testDbDal;
            _httpContextAccessor =  ServiceTool.ServiceProvider.GetService<IHttpContextAccessor>();
        }
        //[LogAspect]
        public bool TestMethod(string serviceToken, string methodName)
        {
            //test
            DynamicParameters parameters = new DynamicParameters();
            parameters.Add("@token", serviceToken);
            parameters.Add("@name",methodName);
            var methodId = _testDbDal.Get<int>("SELECT Id FROM Methods WHERE Name=@name AND Status=1", parameters);
            var result = _testDbDal.GetCount("SELECT Count(Id) FROM Authorizations WHERE Token=@token AND Status=1",parameters);
            var listResult = _testDbDal.GetList<SampleTable>("SELECT * FROM SampleTable WHERE Status=1");
            parameters.Add("@userId",24);
            var user = _testDbDal.Get<Users>("SELECT * FROM Users WHERE UserId=@userId", parameters);

            _httpContextAccessor.SetSession("user",user);
            _httpContextAccessor.GetSession<Users>("user");

           

            return result == 1;
        }

        public DataResponse<dynamic> GetJsonResponseFromUrlTest(string tc)
        {
            var apiUrl = $"https://localhost:44373/api/pbs/GetStaffInfoByTcNumber?serviceToken=token&projectName=Ws&tcNumber={tc}";
            var res = apiUrl.GetJsonResponseFromApi<dynamic>();
            var gsm = res.Data.gsm;
            return  res;
        }

        public DataResponse<StaffInfo> GetJsonResponseFromUrlTest2(string tc)
        {
            var apiUrl = $"https://localhost:44373/api/pbs/GetStaffInfoByTcNumber?serviceToken=token&projectName=Ws&tcNumber={tc}";
            var res = apiUrl.GetJsonResponseFromApi<StaffInfo>();
            var gsm = res.Data.Gsm;
            return  res;
        }
        
        public Response GetJsonResponseFromUrlTest3(string tc)
        {
            var apiUrl = $"https://localhost:44373/api/pbs/GetStaffInfoByTcNumber?serviceToken=token&projectName=Ws&tcNumber={tc}";
            var res = apiUrl.GetJsonResponseFromApi();
            return res;
        }
        public DataResponse<List<PublicationGroup>> GetJsonResponseFromUrlTest4(string mail)
        {
            var apiUrl = $"https://localhost:44373/api/pbs/GetStaffPublicationsList?serviceToken=token&projectName=Ws&email={mail}";
            var res = apiUrl.GetJsonResponseFromApi<List<PublicationGroup>>();
            return  res;
        }
    }
}
