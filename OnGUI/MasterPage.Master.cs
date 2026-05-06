using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using System.Data.SqlClient;

namespace OnGUI
{
    public partial class Site1 : System.Web.UI.MasterPage
    {
        Cau2 xl=new Cau2();
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Page.IsPostBack) return;
            string q = "select * from NhaSanXuat";
            try {
                this.DataList1.DataSource = xl.GetData(q);
                this.DataList1.DataBind();
            }
            catch (SqlException ex) {
            Response.Write(ex.Message);
            }
        }
    }
}