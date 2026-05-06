using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Data;
using System.Data.SqlClient;
using System.ComponentModel.Design;

namespace OnGUI
{
    public class Cau2
    {
        SqlConnection con;
        //Phuong thuc ket noi db
        private void connect()
        {
            con = new SqlConnection(@"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=D:\LEARN\CS385\OnGUI\OnGUI\App_Data\SanXuatVatTu.mdf;Integrated Security=True");
            con.Open();

        }
        //Phuong Thuc dong ket noi db
        private void disconnect()
        {
            if (con.State == ConnectionState.Open)
                con.Close();
        }
        //phuong thuc lay data
        public DataTable GetData(String sql)
        {
            DataTable dt = new DataTable();
            try
            {
                connect();
                SqlDataAdapter da = new SqlDataAdapter(sql, con);
                da.Fill(dt);
            }
            catch { dt = null; }
            finally { disconnect(); }
            return dt;
        }
    }
}