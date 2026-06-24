using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Common;
using System.Linq;
using System.Text;
using Core.Entities;
using Dapper;

namespace Core.DataAccess.Dapper
{
    public class DapperEntityRepositoryBase<TConnection> :IDapperEntityRepository
    where TConnection : MyDbConnection, new()
    {
        public List<TEntity> GetList<TEntity>(string sql, DynamicParameters parameters = null, CommandType commandType = CommandType.Text)
        {
            using (MyDbConnection connection = new TConnection())
            {
                var res = connection._connection.Query<TEntity>(sql, parameters, commandType: commandType).ToList();
                connection.Dispose();
                return res;
            }
        }
        public List<TEntity> GetAllProcedure<TEntity>(string ProcedureAd, DynamicParameters param)
        {
            using (MyDbConnection connection = new TConnection())
            {
                return connection._connection.Query<TEntity>(ProcedureAd, param, commandType: CommandType.StoredProcedure, commandTimeout: 120).ToList();
            }
        }
        public TEntity Get<TEntity>(string sql, DynamicParameters parameters = null, CommandType commandType = CommandType.Text)
        {
            using (MyDbConnection connection = new TConnection())
            {
                var res = connection._connection.Query<TEntity>(sql, parameters, commandType: commandType).FirstOrDefault();
                connection.Dispose();
                return res;
            }
        }
        public List<TEntity> GetListProcedure<TEntity>(string procedureName, object parameters = null)
        {
            using (MyDbConnection connection = new TConnection())
            {
                var res = connection._connection.Query<TEntity>(procedureName, parameters, commandType: CommandType.StoredProcedure, commandTimeout: 120).ToList();
                connection.Dispose();
                return res;
            }
        }
        public List<TEntity> GetProcedure<TEntity>(string procedureName, object parameters = null)
        {
            using (MyDbConnection connection = new TConnection())
            {
                var res = connection._connection.Query<TEntity>(procedureName, parameters, commandType: CommandType.StoredProcedure).ToList();
                connection.Dispose();
                return res;
            }
        }
        public int GetCount(string sql, DynamicParameters parameters = null, CommandType commandType = CommandType.Text)
        {
            using (MyDbConnection connection = new TConnection())
            {
                var res = connection._connection.ExecuteScalar<int>(sql, parameters, commandType: commandType);
                connection.Dispose();
                return res;
            }
        }

        public int Add(string sql, DynamicParameters parameters = null, CommandType commandType = CommandType.Text)
        {
            using (MyDbConnection connection = new TConnection())
            {
                return connection._connection.Execute(sql, parameters, commandType: commandType);
            }
        }
        public int Add<T>(string sql, T entity, CommandType commandType = CommandType.Text)
        {
            using (MyDbConnection connection = new TConnection())
            {
                return connection._connection.Execute(sql, entity, commandType: commandType);
            }
        }
        public int AddAndReturnId(string sql, object parameters = null, CommandType commandType = CommandType.Text)
        {
            using (MyDbConnection connection = new TConnection())
            {
                var res = connection._connection.QuerySingle<int>($"{sql}; SELECT CAST(SCOPE_IDENTITY() as int)",parameters, commandType: commandType);
                connection.Dispose();
                return res;
            }
        }
        public int Update<T>(string sql, DynamicParameters parameters = null, CommandType commandType = CommandType.Text)
        {
            using (MyDbConnection connection = new TConnection())
            {
                return connection._connection.Execute(sql, parameters, commandType: commandType);
            }
        }
        public int Update<T>(string sql, T entity, CommandType commandType = CommandType.Text)
        {
            using (MyDbConnection connection = new TConnection())
            {

                return connection._connection.Execute(sql, entity);
            }
        }
        public int Delete<T>(string sql, DynamicParameters parameters = null, CommandType commandType = CommandType.Text)
        {
            using (MyDbConnection connection = new TConnection())
            {
                return connection._connection.Execute(sql, parameters, commandType: commandType);
            }
        }

        public int Delete<T>(string sql, T entity, CommandType commandType = CommandType.Text)
        {
            using (MyDbConnection connection = new TConnection())
            {
                return connection._connection.Execute(sql, entity, commandType: commandType);
            }
        }
    }
}
