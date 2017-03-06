using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GRH
{
    public partial class Gestion_Service : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAddService_Click(object sender, EventArgs e)
        {
            ClsService ser = new ClsService();
            int res = ser.AddService(txtnumS.Value, txtnomS.Value,ddDiv.SelectedValue);
            Response.Write(res.ToString());
            if (res == 0)
            {
                string message = "Service ajouté avec succées";
                string script = "window.onload = function(){ alert('";
                script += message;
                script += "');";
                script += "window.location = '";
                script += Request.Url.AbsoluteUri;
                script += "'; }";
                ClientScript.RegisterStartupScript(this.GetType(), "Ajout réussie", script, true);
            }
            else
            {
                string message = "Erreur :  Numéro saisie est déjà existe";
                string script = "window.onload = function(){ alert('";
                script += message;
                script += "');";
                script += "window.location = '";
                script += Request.Url.AbsoluteUri;
                script += "'; }";
                ClientScript.RegisterStartupScript(this.GetType(), "Ajout échoué", script, true);
            }
        }
    }
}