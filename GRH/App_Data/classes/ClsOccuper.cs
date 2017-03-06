using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
namespace GRH
{
    public class ClsOccuper : DAL
    {
        public int IdOc { get; }
        public DateTime dateDebut { get; set; }
        public DateTime dateFin { get; set; }
        public string numE { get; set; }
        public string numF { get; set; }
        public string numService { get; set; }


        public ClsOccuper() { }
        public ClsOccuper(int IdOc,DateTime dateDebut,DateTime dateFin, string numE, string numF, string numS)
        {
            this.IdOc = IdOc;
            this.dateDebut = dateDebut;
            this.dateFin = dateFin;
            this.numE = numE;
            this.numF = numF;
            this.numService = numS;
        }
        public ClsOccuper(DateTime dateDebut, DateTime dateFin, string numE, string numF, string numS)
        {
            this.dateDebut = dateDebut;
            this.dateFin = dateFin;
            this.numE = numE;
            this.numF = numF;
            this.numService = numS;
        }
        /*
         * Create Proc SPAddOccuper
            @dateDebut datetime ,
            @dateFin datetime  ,
            @NumE nvarchar(10)  ,
            @NumF nvarchar(10)  ,
            @NumService nvarchar(10) */
        public int AddOccuper(ClsOccuper ocp)
        {
            SqlParameter[] pr = new SqlParameter[5];
            pr[0] = new SqlParameter("@dateDebut", SqlDbType.DateTime);pr[0].Value = ocp.dateDebut;
            pr[1] = new SqlParameter("@dateFin", SqlDbType.DateTime); pr[1].Value = ocp.dateFin;
            pr[2] = new SqlParameter("@NumE", SqlDbType.NVarChar, 10); pr[2].Value = ocp.numE;
            pr[3] = new SqlParameter("@NumF", SqlDbType.NVarChar, 10); pr[3].Value = ocp.numF;
            pr[4] = new SqlParameter("@NumService", SqlDbType.NVarChar, 10); pr[4].Value = ocp.numService;

            return ValueFromSP("SPAddOccuper", pr);
        }
        public int AddOccuper(DateTime dateDebut, DateTime dateFin, string numE, string numF, string numS)
        {
            return AddOccuper(new ClsOccuper(dateDebut, dateFin,numE,numF,numS));
        }
        public int UpdateOccuper(int id, DateTime dateDebut, DateTime dateFin, string numE, string numF, string numS)
        {
            SqlParameter[] pr = new SqlParameter[6];
            pr[0] = new SqlParameter("@dateDebut", SqlDbType.DateTime); pr[0].Value = dateDebut;
            pr[1] = new SqlParameter("@dateFin", SqlDbType.DateTime); pr[1].Value = dateFin;
            pr[2] = new SqlParameter("@NumE", SqlDbType.NVarChar, 10); pr[2].Value = numE;
            pr[3] = new SqlParameter("@NumF", SqlDbType.NVarChar, 10); pr[3].Value = numF;
            pr[4] = new SqlParameter("@NumService", SqlDbType.NVarChar, 10); pr[4].Value = numS;
            pr[5] = new SqlParameter("@IdOc", SqlDbType.Int); pr[5].Value = id;
            return ValueFromSP("SPUpdateFonction", pr);
        }
        public int DeleteOccuper(int id)
        {
            SqlParameter[] pr = new SqlParameter[1];
            pr[0] = new SqlParameter("@IdOc", SqlDbType.Int); pr[0].Value = id;       
            return ValueFromSP("SPDeleteOccuper", pr);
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