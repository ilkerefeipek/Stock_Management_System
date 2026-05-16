using System.Configuration;
using System.Data.SqlClient;
using ilkerefeipek_20232425024.DAL;

namespace ilkerefeipek_20232425024.DAL
{
    public static class DbHelper
    {
        public static SqlConnection GetConnection()
        {
            string connStr = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;
            return new SqlConnection(connStr);
        }
    }
}
