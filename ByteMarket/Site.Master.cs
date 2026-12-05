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
        public string RoleBodyClass = "role-buyer";
        public int WishlistCount = 0;
        public int CartCount = 0;

        SqlConnection con;
        SqlCommand cmd;
        string s = ConfigurationManager.ConnectionStrings["dbstring"].ConnectionString;

        void getcon()
        {
            con = new SqlConnection(s);
            con.Open();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["uid"] == null) return;

            IsLoggedIn = true;
            LoggedUserName = Session["user"] != null ? Session["user"].ToString() : "My Account";

            string rawRole = Session["role"] != null ? Session["role"].ToString().Trim() : "Buyer";
            if (rawRole.Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                LoggedRole = "Admin";
                RoleBodyClass = "role-admin";
            }
            else if (rawRole.Equals("Seller", StringComparison.OrdinalIgnoreCase))
            {
                LoggedRole = "Seller";
                RoleBodyClass = "role-seller";
            }
            else
            {
                LoggedRole = "Buyer";
                RoleBodyClass = "role-buyer";
            }

            if (!string.IsNullOrWhiteSpace(LoggedUserName))
            {
                string[] parts = LoggedUserName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length > 1)
                    LoggedUserAvatar = ("" + parts[0][0] + parts[parts.Length - 1][0]).ToUpper();
                else if (parts.Length == 1)
                    LoggedUserAvatar = parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
            }

            if (LoggedRole == "Buyer" && int.TryParse(Session["uid"].ToString(), out int uid))
            {
                try
                {
                    getcon();

                    cmd = new SqlCommand("SELECT COUNT(*) FROM wishlist_tbl WHERE User_Id = @Uid", con);
                    cmd.Parameters.AddWithValue("@Uid", uid);
                    WishlistCount = Convert.ToInt32(cmd.ExecuteScalar());

                    cmd = new SqlCommand("SELECT ISNULL(SUM(Quantity), 0) FROM cart_tbl WHERE User_Id = @Uid", con);
                    cmd.Parameters.AddWithValue("@Uid", uid);
                    CartCount = Convert.ToInt32(cmd.ExecuteScalar());

                    con.Close();
                }
                catch
                {
                    WishlistCount = 0;
                    CartCount = 0;
                }
            }
        }
    }
}
