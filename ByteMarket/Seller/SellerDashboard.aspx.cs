using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace ByteMarket
{
    public partial class SellerDashboard : Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataSet ds;
        string s = ConfigurationManager.ConnectionStrings["dbstring"].ConnectionString;

        public string SellerName = "";
        public string SellerEmail = "";
        public string SellerMobile = "";
        public string SellerCity = "";
        public string SellerAvatar = "SE";

        void getcon()
        {
            con = new SqlConnection(s);
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["uid"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                LoadSellerProfile();
            }
        }

        void LoadSellerProfile()
        {
            getcon();
            string uid = Session["uid"].ToString();

            // Fetch Email from user_tbl and Profile from seller_tbl
            string query = "SELECT u.Email, s.FullName, s.Mobile, s.City " +
                           "FROM user_tbl u " +
                           "LEFT JOIN seller_tbl s ON u.User_Id = s.User_Id " +
                           "WHERE u.User_Id = " + uid;

            cmd = new SqlCommand(query, con);
            SqlDataReader dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                SellerEmail = dr["Email"].ToString();
                SellerName = dr["FullName"] != DBNull.Value ? dr["FullName"].ToString() : "";
                SellerMobile = dr["Mobile"] != DBNull.Value ? dr["Mobile"].ToString() : "";
                SellerCity = dr["City"] != DBNull.Value ? dr["City"].ToString() : "";

                if (!string.IsNullOrEmpty(SellerName))
                {
                    string[] parts = SellerName.Trim().Split(' ');
                    if (parts.Length > 1)
                    {
                        SellerAvatar = ("" + parts[0][0] + parts[parts.Length - 1][0]).ToUpper();
                    }
                    else if (parts.Length == 1 && parts[0].Length > 0)
                    {
                        SellerAvatar = SellerName.Substring(0, Math.Min(2, SellerName.Length)).ToUpper();
                    }
                }
            }
            dr.Close();
        }
    }
}
