using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace GRH
{
    public partial class Ajout_Employe : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {

        }

        protected void btnAddEmp_Click(object sender, EventArgs e)
        {
            ClsEmploye emp = new ClsEmploye();
            int res = emp.AddEmploye(txtNumE.Value, txtNomE.Value, txtPrenomE.Value, DateTime.Parse(txtDateNaissE.Value), txtVilleE.Value, txtPays.Value, txtEmailE.Value, txtAdresse.Value, ddService.SelectedValue);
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