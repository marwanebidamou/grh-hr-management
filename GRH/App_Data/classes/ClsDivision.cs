using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
namespace GRH
{
    public class ClsDivision : DAL
    {
        public string numDiv { get; set; }
        public string nomDiv { get; set; }

        public ClsDivision() { }
        public ClsDivision(string numDiv,string nomDiv)
        {
            this.numDiv = numDiv;
            this.nomDiv = nomDiv;
        }
        public int AddDivision(ClsDivision div)
        {
            SqlParameter[] pr = new SqlParameter[2];
            pr[0] = new SqlParameter("@NumDiv", SqlDbType.NVarChar, 10);pr[0].Value = div.numDiv;
            pr[1] = new SqlParameter("@NomDiv", SqlDbType.NVarChar, 100); pr[1].Value = div.nomDiv;
            return ValueFromSP("SPAddDivision",pr);
        }
        public int AddDivision(string num,string nom)
        {
            return AddDivision(new ClsDivision(num, nom));
        }
        public int UpdateDivision(string num,string nom)
        {
            SqlParameter[] pr = new SqlParameter[2];
            pr[0] = new SqlParameter("@numDiv", SqlDbType.NVarChar, 10); pr[0].Value = num;
            pr[1] = new SqlParameter("@nomDiv", SqlDbType.NVarChar, 100); pr[1].Value = nom;
            return ValueFromSP("SPUpdateDivision", pr);
        }
        public int Delete(string num)
        {
            SqlParameter[] pr = new SqlParameter[1];
            pr[0] = new SqlParameter("@numDiv", SqlDbType.NVarChar, 10); pr[0].Value = num;       
            return ValueFromSP("SPDeleteDivision", pr);
        }
        public  DataTable GetAllDivision()
        {
            return DataFromSP("SPGetAllDivision", null);
        }
        public ClsDivision GetDivisionByNum(string num)
        {
            DataTable dt = SearchinTable("Division", "NumDiv", num);
            if (dt.Rows.Count!=0)
            {
                ClsDivision c = new ClsDivision(dt.Rows[0][0].ToString(), dt.Rows[0][1].ToString());
                return c;
            }
            return null;
        }
        // GetServicesOfDiv(@numDiv nvarchar(10)
        public DataTable GetServicesOfDivision(string numDiv)
        {
            SqlParameter[] pr = new SqlParameter[1];
            pr[0] = new SqlParameter("@numDiv", SqlDbType.NVarChar, 10); pr[0].Value = numDiv;
            return DataFromSP("GetServicesOfDivision", pr);
        }
    }
}