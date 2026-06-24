using System;
using System.Collections.Generic;
using System.Text;
using Core.Utilities.Results;
using Entities.Concrete;

namespace Business.Abstract
{
    public interface ITestService
    {
        bool TestMethod(string serviceToken, string methodName);
        DataResponse<dynamic> GetJsonResponseFromUrlTest(string tc);
        DataResponse<StaffInfo> GetJsonResponseFromUrlTest2(string tc);
        Response GetJsonResponseFromUrlTest3(string tc);
        DataResponse<List<PublicationGroup>> GetJsonResponseFromUrlTest4(string mail);
    }
}
