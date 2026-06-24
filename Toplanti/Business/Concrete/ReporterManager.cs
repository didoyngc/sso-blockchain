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
    public class ReporterManager : IReporterService
    {
        private ITYDbDal _tyDal;
        private Session _session;
        public ReporterManager(ITYDbDal tyDal)
        {
            _tyDal = tyDal;
            _session = new Session();
        }
        public List<AllMeetingInfo> PagingAllReporterMeetingsInfo(string searchText)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@searchText", searchText);
            parameters.Add("@userId", _session.User.UserID);
            return _tyDal.GetAllProcedure<AllMeetingInfo>("ReporterMeetingsInfo", parameters);
        }
    }
}
