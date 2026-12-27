using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Safeart
{
    public partial class CtrlConfirmar : System.Web.UI.UserControl
    {
        // La página puede pasar los textos ya traducidos
        public string Titulo { get; set; }
        public string TextoAceptar { get; set; }
        public string TextoCancelar { get; set; }

        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}