using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace ByteMarket
{
    public partial class Login : Page
    {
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
        }

        protected void btnlogin_Click(object sender, EventArgs e)
        {
            string email = txteml.Text.Trim();
            string password = txtpass.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ClientScript.RegisterStartupScript(GetType(), "loginAlert", "alert('Please enter Email and Password.');", true);
                return;
            }

            getcon();

            string query = "SELECT u.User_Id, u.Role, COALESCE(b.FullName, s.FullName, u.Email) AS DisplayName " +
                           "FROM user_tbl u " +
                           "LEFT JOIN buyer_tbl b ON u.User_Id = b.User_Id " +
                           "LEFT JOIN seller_tbl s ON u.User_Id = s.User_Id " +
                           "WHERE u.Email = @Email AND u.Password = @Password";

            cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Password", password);
            SqlDataReader dr = cmd.ExecuteReader();

            if (!dr.Read())
            {
                dr.Close();
                con.Close();
                ClientScript.RegisterStartupScript(GetType(), "loginFail", "alert('Invalid Email or Password.');", true);
                return;
            }

            string role = dr["Role"].ToString().Trim();
            Session["uid"] = dr["User_Id"].ToString();
            Session["user"] = dr["DisplayName"].ToString();
            Session["email"] = email;
            Session["role"] = role;

            dr.Close();
            con.Close();

            if (role.Equals("Seller", StringComparison.OrdinalIgnoreCase))
                Response.Redirect("Seller/SellerDashboard.aspx");
            else if (role.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                Response.Redirect("Admin/AdminDashboard.aspx");
            else
                Response.Redirect("User/BuyerDashboard.aspx");
        }
    }
}
