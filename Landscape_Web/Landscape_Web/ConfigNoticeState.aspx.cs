using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace Landscape.Web
{
    public partial class ConfigNoticeState : System.Web.UI.Page
    {
        protected void Page_PreInit(object sender, EventArgs e)
        {
            if (Request.QueryString["d"] != null)
                this.MasterPageFile = "Empty.Master";
        }

        protected void Page_Load(object sender, EventArgs e)
        {

        }
    }
}