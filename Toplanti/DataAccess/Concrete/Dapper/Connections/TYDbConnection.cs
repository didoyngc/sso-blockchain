using Microsoft.Data.SqlClient;
using Core.DataAccess.Dapper;

namespace DataAccess.Concrete.Dapper.Connections
{
    public class TYDbConnection:MyDbConnection 
    {
        public TYDbConnection()
        {

            //_connection = new SqlConnection("Data Source=plesk-sql.msku.edu.tr;Initial Catalog=;User Id=didem;Password=
            //d1_3m.Y4*Sq");
            _connection = new SqlConnection(@"Data Source=(localdb)\mssqllocaldb;Initial Catalog=ToplantiDb;Integrated Security=true;Pooling=False");
        }
    }
}
