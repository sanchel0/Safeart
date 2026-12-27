using BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class Mantenimiento : BasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!new DigitoVerificadorBLL().HayInconsistencias())
            {
                Response.Redirect("~/Index.aspx", false);
                Context.ApplicationInstance.CompleteRequest();
                return;
            }
        }
    }
}