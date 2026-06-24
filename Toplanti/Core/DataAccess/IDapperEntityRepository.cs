using System;
using System.Collections.Generic;
using System.Data;
using System.Text;
using Core.Entities;
using Dapper;

namespace Core.DataAccess
{
    public interface IDapperEntityRepository
    {
        List<T> GetList<T>(string sql, DynamicParameters parameters =null, CommandType commandType = CommandType.Text);
        List<T> GetAllProcedure<T>(string ProcedureAd, DynamicParameters param);
        T Get<T>(string sql, DynamicParameters parameters = null, CommandType commandType = CommandType.Text);
        List<T> GetListProcedure<T>(string procedureName, object parameters = null);
        List<T> GetProcedure<T>(string procedureName, object parameters = null);
        int GetCount(string sql, DynamicParameters parameters = null, CommandType commandType = CommandType.Text);
        int Add(string sql, DynamicParameters parameters = null, CommandType commandType = CommandType.Text);
        int Add<T>(string sql, T entity, CommandType commandType = CommandType.Text);
        int AddAndReturnId(string sql, object parameters = null, CommandType commandType = CommandType.Text);
        int Update<T>(string sql, DynamicParameters parameters = null, CommandType commandType = CommandType.Text);
        int Update<T>(string sql, T entity, CommandType commandType = CommandType.Text);
        int Delete<T>(string sql, DynamicParameters parameters = null, CommandType commandType = CommandType.Text);
        int Delete<T>(string sql, T entity, CommandType commandType = CommandType.Text);
    }
}
