using System.Data.SqlClient;
using Nexa_ERP.Security;

namespace Nexa_ERP.Connection
{
    public class DatabaseConectionAccounts
    {
        public SqlConnection openConnection()
        {
            return BranchContext.OpenBranch("Accounts");
        }
    }
}
