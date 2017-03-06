using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.Configuration;
namespace GRH
{

    public class DAL
    {
        public SqlConnection SqlConnection;
        //This constructor initialize sqlConnexion object
        public DAL()
        {
            SqlConnection = new SqlConnection("Data Source=localhost;Initial Catalog=GRH;Integrated Security=True");

        }
        //Method for open connection
        public void Connect()
        {
            if (SqlConnection.State!=ConnectionState.Open)
            {
                SqlConnection.Open();
            }
        }
        //Method for close connection
        public void Disconnect()
        {
            if (SqlConnection.State == ConnectionState.Open)
            {
                SqlConnection.Close();
            }
        }
        //Method to read data from database
        public DataTable DataFromSP(string Stored_Procedure,SqlParameter[] Parameters)
        {
            Connect();
            SqlCommand SqlCmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlCmd.Connection = SqlConnection;
            SqlCmd.CommandType = CommandType.StoredProcedure;
            SqlCmd.CommandText = Stored_Procedure;
            if (Parameters!=null)
            {
                //Meth 1
                for (int i = 0; i < Parameters.Length; i++)
                {  //Parameters[i].Value = !string.IsNullOrEmpty(Parameters[i].Value.ToString()) ? Parameters[i].Value : (object)DBNull.Value;
                    SqlCmd.Parameters.Add(Parameters[i]);
                }
                //Meth 2
                //SqlCmd.Parameters.AddRange(Parameters);
            }
            da = new SqlDataAdapter(SqlCmd);
            DataTable dt = new DataTable();
            da.Fill(dt);
            Disconnect();
            return dt;
        }
        public int ValueFromSP(string Stored_Procedure, SqlParameter[] Parameters)
        {
            SqlCommand SqlCmd = new SqlCommand();
            Connect();
            SqlCmd.Connection = SqlConnection;
            SqlCmd.CommandType = CommandType.StoredProcedure;
            SqlCmd.CommandText = Stored_Procedure;
            if (Parameters != null)
            {
                
                for (int i = 0; i < Parameters.Length; i++)
                {
                    //Parameters[i].Value=!string.IsNullOrEmpty(Parameters[i].Value.ToString()) ? Parameters[i].Value : (object)DBNull.Value;
                    
                    SqlCmd.Parameters.Add(Parameters[i]);                    
                }
            }
            int res=(int)SqlCmd.ExecuteScalar();
            Disconnect();
            return res;
        }

        //Method to Insert , update , delete data from database
        public void ExecuteCommande(string Stored_Procedure, SqlParameter[] Parameters)
        {
            Connect();
            SqlCommand SqlCmd = new SqlCommand();
            SqlCmd.Connection = SqlConnection;
            SqlCmd.CommandType = CommandType.StoredProcedure;
            SqlCmd.CommandText = Stored_Procedure;
            if (Parameters != null)
            {
                SqlCmd.Parameters.AddRange(Parameters);
            }
            SqlCmd.ExecuteNonQuery();
            Disconnect();
        }

        

        public DataTable DataFromTable(String Table)
        {
            Connect();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlCommand SqlCmd = new SqlCommand();
            SqlCmd.CommandText = "SELECT * FROM " + Table;
            SqlCmd.Connection = SqlConnection;
            da.SelectCommand = SqlCmd;
            DataTable dt= new DataTable();
            da.Fill(dt);
            Disconnect();
            return dt;
        }

        public DataTable DTFromCmd(String Command)
        {
            Connect();
            SqlCommand SqlCmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlCmd.CommandText = Command;
            SqlCmd.Connection = SqlConnection;
            da.SelectCommand = SqlCmd;
            DataTable d = new DataTable();
            da.Fill(d);
            Disconnect();
            return d;
        }
        public DataTable SearchinTable(String TableName,String Column,String Value)
        {
            
            SqlCommand SqlCmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlCmd = new SqlCommand();
            da = new SqlDataAdapter();
            
            SqlCmd.CommandText = "SELECT DISTINCT *  FROM " + TableName + " Where [" + Column + "] = '" + Value+"'";
            //MessageBox.Show(SqlCmd.CommandText);
            SqlCmd.Connection = SqlConnection;
            da.SelectCommand = SqlCmd;
            Connect();
            DataTable dt = new DataTable();
            da.Fill(dt);
            Disconnect();
            return dt;
        }
        public DataTable SearchinTable(String TableName, String Column, int Value)
        {

            SqlCommand SqlCmd = new SqlCommand();
            SqlDataAdapter da = new SqlDataAdapter();
            SqlCmd = new SqlCommand();
            da = new SqlDataAdapter();

            SqlCmd.CommandText = "SELECT DISTINCT *  FROM " + TableName + " Where [" + Column + "] = " + Value;
            //MessageBox.Show(SqlCmd.CommandText);
            SqlCmd.Connection = SqlConnection;
            da.SelectCommand = SqlCmd;
            Connect();
            DataTable dt = new DataTable();
            da.Fill(dt);
            Disconnect();
            return dt;
        }
        

        
    }
}