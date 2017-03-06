using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
namespace GRH
{
    public class ClsEmploye : DAL
    {
        public string numE { get; set; }
        public string nomE { get; set; }
        public string prenomE { get; set; }
        public DateTime dateE { get; set; }
        public string villeE { get; set; }
        public string paysE { get; set; }
        public string emailE { get; set; }
        public string adresseE { get; set; }
        public string numService { get; set; }


        public ClsEmploye() { }
        public ClsEmploye(string numE,string nomE,string prenomE,DateTime dateE,string villeE,string paysE,string emailE,string adresseE,string numService)
        {
            this.numE = numE;
            this.nomE = nomE;
            this.prenomE = prenomE;
            this.dateE = dateE;
            this.villeE = villeE;
            this.paysE = paysE;
            this.emailE = emailE;
            this.adresseE = adresseE;
            this.numService = numService;
        }
        public int AddEmploye(ClsEmploye em)
        {
            SqlParameter[] pr = new SqlParameter[9];
            //@NumE, @NomE, @PrenomE, @DateNaissE, @VilleE, @PayeE, @EmailE, @AdresseE, @NumService
            pr[0] = new SqlParameter("@NumE", SqlDbType.NVarChar, 10);pr[0].Value = em.numE;
            pr[1] = new SqlParameter("@NomE", SqlDbType.NVarChar, 200); pr[1].Value = em.nomE;
            pr[2] = new SqlParameter("@PrenomE", SqlDbType.NVarChar, 200); pr[2].Value = em.prenomE;
            pr[3] = new SqlParameter("@DateNaissE", SqlDbType.DateTime); pr[3].Value = em.dateE;
            pr[4] = new SqlParameter("@VilleE", SqlDbType.NVarChar, 100); pr[4].Value = em.villeE;
            pr[5] = new SqlParameter("@PayeE", SqlDbType.NVarChar, 100); pr[5].Value = em.paysE;
            pr[6] = new SqlParameter("@EmailE", SqlDbType.NVarChar, 200); pr[6].Value = em.emailE;
            pr[7] = new SqlParameter("@AdresseE", SqlDbType.NVarChar, 250); pr[7].Value = em.adresseE;
            pr[8] = new SqlParameter("@NumService", SqlDbType.NVarChar, 10); pr[8].Value = em.numService;
            return ValueFromSP("SPAddEmploye", pr);
        }
        public int AddEmploye(string numE, string nomE, string prenomE, DateTime dateE, string villeE, string paysE, string emailE, string adresseE, string numService)
        {
            return AddEmploye(new ClsEmploye(numE, nomE,prenomE,dateE,villeE,paysE,emailE,adresseE,numService));
        }
        public int UpdateEmploye(string numE, string nomE, string prenomE, DateTime dateE, string villeE, string paysE, string emailE, string adresseE, string numService)
        {
            SqlParameter[] pr = new SqlParameter[9];
            pr[0] = new SqlParameter("@NumE", SqlDbType.NVarChar, 10); pr[0].Value = numE;
            pr[1] = new SqlParameter("@NomE", SqlDbType.NVarChar, 200); pr[1].Value = nomE;
            pr[2] = new SqlParameter("@PrenomE", SqlDbType.NVarChar, 200); pr[2].Value = prenomE;
            pr[3] = new SqlParameter("@DateNaissE", SqlDbType.DateTime); pr[3].Value = dateE;
            pr[4] = new SqlParameter("@VilleE", SqlDbType.NVarChar, 100); pr[4].Value = villeE;
            pr[5] = new SqlParameter("@PayeE", SqlDbType.NVarChar, 100); pr[5].Value = paysE;
            pr[6] = new SqlParameter("@EmailE", SqlDbType.NVarChar, 200); pr[6].Value = emailE;
            pr[7] = new SqlParameter("@AdresseE", SqlDbType.NVarChar, 250); pr[7].Value = adresseE;
            pr[8] = new SqlParameter("@NumService", SqlDbType.NVarChar, 10); pr[8].Value = numService;
            return ValueFromSP("SPUpdateEmploye", pr);
        }
        public int DeleteEmploye(string num)
        {
            SqlParameter[] pr = new SqlParameter[1];
            pr[0] = new SqlParameter("@NumE", SqlDbType.NVarChar, 10); pr[0].Value = num;       
            return ValueFromSP("SPDeleteEmploye", pr);
        }
        public DataTable SearchEmployeByVal(string numService,string valeur)
        {
            SqlParameter[] pr = new SqlParameter[2];
            pr[0] = new SqlParameter("@numService", SqlDbType.NVarChar, 10); pr[0].Value = numService;
            pr[1] = new SqlParameter("@valeur", SqlDbType.NVarChar, 200); pr[1].Value = valeur;
            return DataFromSP("SPSearchEmploye", pr);
        }
        public DataTable GetHistoryOfEmploye(string numE)
        {
            SqlParameter[] pr = new SqlParameter[1];
            pr[0] = new SqlParameter("@numE", SqlDbType.NVarChar, 10); pr[0].Value = numE;
            return DataFromSP("GetHistoryOfEmploye", pr);
        }
        /*public DataTable GetAllDivision()
        {
            return DataFromSP("SPGetAllDivision", null);
        }*/

    }
}