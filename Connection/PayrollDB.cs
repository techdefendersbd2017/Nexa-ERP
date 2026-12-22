using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Web;

namespace Nexa_ERP.Connection
{
    public class PayrollDB
    {
        private readonly string connString = @"Server=.; Database=Tech_Pay; User Id=sa; Password=bip1#;";  // Local Connection
        //private readonly string connString = @"Server=192.168.10.90; Database=Tech_Pay; User Id=sa; Password=bip1#;";  // eS Times Connection
        //private readonly string connString = @"Server=192.168.30.254; Database=Tech_Pay; User Id=sa; Password=bip1#;";  // peacock garments print Connection
        //private readonly string connString = @"Server=103.125.255.21,9438; Database=techpay; User Id=techdefenders_bd; Password=KamrujamaN@12110;";  // Stander DB Connection
        //private readonly string connString = @"Server=103.125.255.21,9438;Database=ananpayroll;User Id=techdefendersbd;Password=KamrujamaN@12110;"; // ANAN DB Connection
        public SqlConnection openConnection()
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();
            return con;
        }
    }

    public class Database_SchoolConnection
    {
        private readonly string connString = @"Server=103.125.255.21,9438; Database=NexaSchool; User Id=techdefenders_bd; Password=KamrujamaN@12110;";

        public SqlConnection openConnection()
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();
            return con;
        }
    }

    public class Database_Connection
    {
        private readonly string connString = @"Server=103.125.255.21,9438; Database=NexaMaster; User Id=techdefenders_bd; Password=KamrujamaN@12110;";

        public SqlConnection openConnection()
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();
            return con;
        }
    }

    public class zkDatabaseConnection
    {
        private readonly string connString = @"Server=.; Database=ZK_Access; User Id=sa; Password=bip1#;";

        public SqlConnection openConnection()
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();
            return con;
        }
    }

    public class HikDatabaseConnection
    {
        private readonly string connString = @"Server=103.125.255.21,9438; Database=NexaMaster; User Id=techdefenders_bd; Password=KamrujamaN@12110;";

        public SqlConnection openConnection()
        {
            SqlConnection con = new SqlConnection(connString);
            con.Open();
            return con;
        }
    }

    // Login ও User Entry দুই জায়গায় একই hash (MD5 -> Base64), desktop এর মতো
    public static class UserSecurity
    {
        public static string Encrypt(string value)
        {
            using (MD5 md5 = MD5.Create())
            {
                byte[] data = md5.ComputeHash(Encoding.UTF8.GetBytes(value));
                return Convert.ToBase64String(data);
            }
        }
    }
}