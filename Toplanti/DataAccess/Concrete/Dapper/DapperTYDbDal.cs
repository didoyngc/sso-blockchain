using System;
using System.Collections.Generic;
using System.Text;
using Core.DataAccess.Dapper;
using DataAccess.Abstract;
using DataAccess.Concrete.Dapper.Connections;

namespace DataAccess.Concrete.Dapper
{
    public class DapperTYDbDal:DapperEntityRepositoryBase<TYDbConnection>,ITYDbDal
    {
    }
}
