using System;
using System.Collections.Generic;
using System.Text;
using Core.DataAccess;

namespace Core.CrossCuttingConcerns.Logging.MuLogger
{
    public interface IMuLoggerService
    {
        void Success(dynamic _object);
        void Error(dynamic _object);
        void Fatal(dynamic _object);
        void SetRepo(IDapperEntityRepository repo);
    }
}
