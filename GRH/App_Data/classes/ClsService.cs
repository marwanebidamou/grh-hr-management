using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
namespace GRH
{
    public class ClsService : DAL
    {
        public string numSevice { get; set; }
        public string nomService { get; set; }
        public string numDivision { get; set; }

        public ClsService() { }
        public ClsService(string numS,string nomS,string numDiv)
        {
            this.numSevice = numS;
            this.nomService = nomS;
            this.numDivision = numDiv;
        }
        public int AddService(ClsService Se)
        {
            SqlParameter[] pr = new SqlParameter[3];
            pr[0] = new SqlParameter("@NumService", SqlDbType.NVarChar, 10);pr[0].Value = Se.numSevice;
            pr[1] = new SqlParameter("@NomService", SqlDbType.NVarChar, 100); pr[1].Value = Se.nomService;
            pr[2] = new SqlParameter("@NumDiv", SqlDbType.NVarChar, 10); pr[2].Value = Se.numDivision;

            return ValueFromSP("SPAddService",pr);
        }
        public int AddService(string numS,string nomS,string numDiv)
        {
            return AddService(new ClsService(numS, nomS,numDiv));
        }
        public int UpdateService(string numS,string nomS,string numDiv)
        {
            SqlParameter[] pr = new SqlParameter[3];
            pr[0] = new SqlParameter("@NumService", SqlDbType.NVarChar, 10); pr[0].Value = numS;
            pr[1] = new SqlParameter("@NomService", SqlDbType.NVarChar, 100); pr[1].Value = nomS;
            pr[2] = new SqlParameter("@NumDiv", SqlDbType.NVarChar, 10); pr[2].Value = numDiv;

            return ValueFromSP("SPUpdateService", pr);
        }
        public int DeleteService(string num)
        {
            SqlParameter[] pr = new SqlParameter[1];
            pr[0] = new SqlParameter("@NumService", SqlDbType.NVarChar, 10); pr[0].Value = num;       
            return ValueFromSP("SPDeleteService", pr);
        }

        public DataTable GetEmployesOfService(string numService)
        {
            SqlParameter[] pr = new SqlParameter[1];
            pr[0] = new SqlParameter("@@numService", SqlDbType.NVarChar, 10); pr[0].Value = numService;
            return DataFromSP("GetEmployesOfService", pr);
        }

    }
}