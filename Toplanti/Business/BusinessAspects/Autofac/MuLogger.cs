using Core.Utilities.Interceptors;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using Castle.DynamicProxy;
using Core.CrossCuttingConcerns.Logging;
using Core.CrossCuttingConcerns.Logging.MuLogger;
using Core.Extensions;
using Core.Utilities.IoC;
using Core.Utilities.Results;
using DataAccess.Abstract;
using DataAccess.Concrete.Dapper;
using Entities.Concrete;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;

namespace Business.BusinessAspects.Autofac
{
    public class MuLogger:MethodInterception
    {
        private double _duration;
        private Stopwatch _stopwatch;
        private IHttpContextAccessor _httpContextAccessor;
        private IMuLoggerService _logger;
        private string _processName;
        private bool _withParams;

        public MuLogger()
        {
            InitializeLogAspect();
        }
        public MuLogger(string processName)
        {
            InitializeLogAspect();
            _processName = processName;
            _withParams = true;
        }
        public MuLogger(bool withParams)
        {
            InitializeLogAspect();
            _withParams = withParams;
        }
        public MuLogger(string processName, bool withParams)
        {
            InitializeLogAspect();
            _processName = processName;
            _withParams = withParams;
        }
        private void InitializeLogAspect()
        {
            _stopwatch = ServiceTool.ServiceProvider.GetService<Stopwatch>();
            _httpContextAccessor = ServiceTool.ServiceProvider.GetService<IHttpContextAccessor>();
            _logger = ServiceTool.ServiceProvider.GetService<IMuLoggerService>();
            var repo = (ITYDbDal)Activator.CreateInstance(typeof(DapperTYDbDal)); // database service dalı gösterilicek
            _logger.SetRepo(repo);
        }
        protected override void OnBefore(IInvocation invocation)
        {
            try
            {
                _stopwatch.Reset();
                _stopwatch.Start();
            }
            catch (Exception e)
            {
                OnException(invocation, e);
                throw;
            }
        }

        protected override void OnAfter(IInvocation invocation)
        {
            _duration = _stopwatch.Elapsed.TotalSeconds;
            var returnValue = (Result)invocation.ReturnValue;
            var logDetails = GetLogDetail(invocation);
            logDetails.Message = returnValue.Message;

            if (!returnValue.Success)
            {
                _logger.Error(logDetails);
            }
            else
            {
                _logger.Success(logDetails);
            }
            _stopwatch.Reset();
        }

        protected override void OnException(IInvocation invocation, Exception e)
        {
            _duration = _stopwatch.Elapsed.TotalSeconds;
            var logDetails = GetLogDetail(invocation);
            logDetails.Message = e.Message;
            _logger.Fatal(logDetails);
            _stopwatch.Reset();
        }

        private TYLogs GetLogDetail(IInvocation invocation)
        {
            var logParameters = new List<LogParameter>();
            for (int i = 0; i < invocation.Arguments.Length; i++)
            {
                logParameters.Add(new LogParameter
                {
                    Name = invocation.GetConcreteMethod().GetParameters()[i].Name,
                    Value = invocation.Arguments[i]
                });
            }

            var logDetail = new TYLogs()
            {
                UserId = _httpContextAccessor.HttpContext.GetSession<Users>("User")?.UserID,
                //UrrId = _httpContextAccessor.HttpContext.GetSession<UserRole>("SelectedRole").UrrId,
              //  ProcessName = _processName ?? invocation.Method.Name,
                MethodName = invocation.Method.Name,
               // SourceUrl = _httpContextAccessor.HttpContext.Request.Path,
                Ip = _httpContextAccessor.HttpContext.Connection.RemoteIpAddress.ToString(),
                LogTime = DateTime.Now,
                Duration = _duration
            };

            if (_withParams)
            {
                var settings = new JsonSerializerSettings
                {
                    ContractResolver = new DefaultContractResolver(),
                    Formatting = Formatting.Indented
                };
                logDetail.Parameters = JsonConvert.SerializeObject(logParameters, settings);
            }
            return logDetail;
        }
    }
}
