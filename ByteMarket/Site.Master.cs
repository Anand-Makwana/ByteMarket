using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace ByteMarket
{
    public partial class Site : MasterPage
    {
        public bool IsLoggedIn = false;
        public string LoggedUserName = "";
        public string LoggedUserAvatar = "AR";
        public string LoggedRole = "";
        public int WishlistCount = 0;
        public int CartCount = 0;

        SqlConnection con;
        SqlCommand cmd;
        string s = ConfigurationManager.ConnectionStrings["dbstring"].ConnectionString;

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
            if (Session["uid"] != null)
            {
                IsLoggedIn = true;
                LoggedUserName = Session["user"] != null ? Session["user"].ToString() : "My Account";
                LoggedRole = Session["role"] != null ? Session["role"].ToString() : "Buyer";

                if (!string.IsNullOrEmpty(LoggedUserName))
                {
                    string[] parts = LoggedUserName.Trim().Split(' ');
                    if (parts.Length > 1)
                    {
                        LoggedUserAvatar = ("" + parts[0][0] + parts[parts.Length - 1][0]).ToUpper();
                    }
                    else if (parts.Length == 1 && parts[0].Length > 0)
                    {
                        LoggedUserAvatar = LoggedUserName.Substring(0, Math.Min(2, LoggedUserName.Length)).ToUpper();
                    }
                }

                // Fetch real Wishlist and Cart count directly from database
                try
                {
                    getcon();
                    string uid = Session["uid"].ToString();

                    cmd = new SqlCommand("SELECT COUNT(*) FROM wishlist_tbl WHERE User_Id=" + uid, con);
                    WishlistCount = Convert.ToInt32(cmd.ExecuteScalar());

                    cmd = new SqlCommand("SELECT ISNULL(SUM(Quantity), 0) FROM cart_tbl WHERE User_Id=" + uid, con);
                    CartCount = Convert.ToInt32(cmd.ExecuteScalar());
                }
                catch (Exception)
                {
                    WishlistCount = 0;
                    CartCount = 0;
                }
                finally
                {
                    if (con != null && con.State == ConnectionState.Open)
                    {
                        con.Close();
                    }
                }
            }
        }
    }
}
