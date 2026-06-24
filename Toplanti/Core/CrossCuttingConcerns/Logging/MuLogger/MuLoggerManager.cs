using System;
using System.Collections.Generic;
using System.Text;
using Core.DataAccess;
using Core.Utilities.IoC;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CrossCuttingConcerns.Logging.MuLogger
{
    public class MuLoggerManager:IMuLoggerService
    {
        private IDapperEntityRepository _repo;
        private IConfiguration _config;
        public MuLoggerManager()
        {
            _config = ServiceTool.ServiceProvider.GetService<IConfiguration>();
        }
        public void Success(dynamic _object)
        {
            WriteLog("SUCCESS",_object);
        }
        public void Error(dynamic _object)
        {
            WriteLog("ERROR",_object);
        }
        public void Fatal(dynamic _object)
        {
            WriteLog("FATAL",_object);
        }
        public void SetRepo(IDapperEntityRepository repo)
        {
            _repo = repo;
        }
        private void WriteLog(string audit, dynamic _object)
        {
            if(_repo != null){
                _object.Audit = audit;
                _repo.Add(_config.GetValue<string>("LoggerSql"),_object);
            }
        }
    }
}
