using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
namespace GRH
{
    public class ClsFonction : DAL
    {
        public string numF { get; set; }
        public string nomF { get; set; }

        public ClsFonction() { }
        public ClsFonction(string numF, string nomF)
        {
            this.numF = numF;
            this.nomF = nomF;
        }
        public int AddFonction(ClsFonction fct)
        {
            SqlParameter[] pr = new SqlParameter[2];
            pr[0] = new SqlParameter("@numF", SqlDbType.NVarChar, 10);pr[0].Value = fct.numF;
            pr[1] = new SqlParameter("@nomF", SqlDbType.NVarChar, 200); pr[1].Value = fct.nomF;
            return ValueFromSP("SPAddFonction", pr);
        }
        public int AddFonction(string num,string nom)
        {
            return AddFonction(new ClsFonction(num, nom));
        }
        public int UpdateFonction(string num,string nom)
        {
            SqlParameter[] pr = new SqlParameter[2];
            pr[0] = new SqlParameter("@numF", SqlDbType.NVarChar, 10); pr[0].Value = num;
            pr[1] = new SqlParameter("@nomF", SqlDbType.NVarChar, 200); pr[1].Value = nom;
            return ValueFromSP("SPUpdateFonction", pr);
        }
        public int DeleteFonction(string num)
        {
            SqlParameter[] pr = new SqlParameter[1];
            pr[0] = new SqlParameter("@numF", SqlDbType.NVarChar, 10); pr[0].Value = num;       
            return ValueFromSP("SPDeleteFonction", pr);
        }
        public  DataTable GetAllFonction()
        {
            return DataFromSP("SPGetAllFonction", null);
        }
        public ClsFonction GetFonctionByNum(string num)
        {
            DataTable dt = SearchinTable("Donction", "NumF", num);
            if (dt.Rows.Count!=0)
            {
                ClsFonction f = new ClsFonction(dt.Rows[0][0].ToString(), dt.Rows[0][1].ToString());
                return f;
            }
            return null;
        }
    }
}