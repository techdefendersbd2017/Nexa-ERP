using System.Data.SqlClient;
using Nexa_ERP.Security;

namespace Nexa_ERP.Connection
{
    public class DatabaseConnectionMerchandising
    {
        private SqlConnection con;

        // আগের মতোই একই অবজেক্ট বারবার ব্যবহার হয়। Session পাওয়ার পর কানেকশন তৈরি হয়।
        public SqlConnection openConnection()
        {
            if (con == null || string.IsNullOrEmpty(con.ConnectionString))
                con = new SqlConnection(BranchContext.BranchConnectionString("Merchandising"));
            if (con.State == System.Data.ConnectionState.Closed)
            {
                con.Open();
            }
            return con;
        }
    }
}
