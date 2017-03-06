using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
namespace GRH
{
   
    public partial class Recherche_Employe : System.Web.UI.Page
    {
        DAL d = new DAL();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!this.IsPostBack)
            {
                DataTable dtService = new DataTable();
                dtService = d.DataFromTable("V_ServiceDD");
                cmbService.Items.Add(new ListItem("Tous les services","%"));
                for(int i=0;i<dtService.Rows.Count;i++)
                {
                    cmbService.Items.Add(new ListItem(dtService.Rows[i]["NumNom"].ToString(), dtService.Rows[i]["NumNom"].ToString()));
                }
                cmbDivision.Items.Add(new ListItem("Tous les divisions", "%"));              


            }
            else
            {
                foreach (String key in Request.QueryString.AllKeys)
                {
                    Response.Write("Key: " + key + " Value: " + Request.QueryString[key]);
                }
            }
        }

       
    }
}