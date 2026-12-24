using System;

namespace Nexa_ERP.ERPConfiguration.UserAuthorization
{
    // Branch ছাড়া পারমিশন সেভ করা বন্ধ: সব কাজ এখন RoleToModulePermission পেজে
    public partial class RoleWiseChartOfMenuPermission : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            Response.Redirect("~/ERPConfiguration/UserAuthorization/RoleToModulePermission.aspx", false);
            Context.ApplicationInstance.CompleteRequest();
        }
    }
}
