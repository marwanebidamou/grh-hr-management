using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GRH
{
    public partial class test : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DAL d = new DAL();
            GridView1.DataSource = d.DataFromTable("V_Employe");
            GridView1.DataBind();
        }
    }
}