using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace ByteMarket
{
    public partial class Register : Page
    {
        SqlConnection con;
        SqlCommand cmd;
        string s = ConfigurationManager.ConnectionStrings["dbstring"].ConnectionString;

        void getcon()
        {
            con = new SqlConnection(s);
            con.Open();
        }

        void clear()
        {
            txtregname.Text = "";
            txtregemail.Text = "";
            txtregpass.Text = "";
            txtregmobile.Text = "";
            txtregcity.Text = "";
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack && string.Equals(Request.QueryString["role"], "Seller", StringComparison.OrdinalIgnoreCase))
            {
                ddlrole.SelectedValue = "Seller";
            }
        }

        protected void btnreg_Click(object sender, EventArgs e)
        {
            string name = txtregname.Text.Trim();
            string email = txtregemail.Text.Trim();
            string password = txtregpass.Text.Trim();
            string role = ddlrole.SelectedValue == "Seller" ? "Seller" : "Buyer";
            string mobile = string.IsNullOrEmpty(txtregmobile.Text.Trim()) ? "-" : txtregmobile.Text.Trim();
            string city = string.IsNullOrEmpty(txtregcity.Text.Trim()) ? "-" : txtregcity.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ClientScript.RegisterStartupScript(GetType(), "regFields", "alert('Please fill in Name, Email and Password.');", true);
                return;
            }

            getcon();

            cmd = new SqlCommand("SELECT COUNT(*) FROM user_tbl WHERE Email = @Email", con);
            cmd.Parameters.AddWithValue("@Email", email);
            if (Convert.ToInt32(cmd.ExecuteScalar()) > 0)
            {
                con.Close();
                ClientScript.RegisterStartupScript(GetType(), "regExists", "alert('Email already registered! Please sign in.');", true);
                return;
            }

            cmd = new SqlCommand("INSERT INTO user_tbl (Email, Password, Role) VALUES (@Email, @Password, @Role); SELECT SCOPE_IDENTITY();", con);
            cmd.Parameters.AddWithValue("@Email", email);
            cmd.Parameters.AddWithValue("@Password", password);
            cmd.Parameters.AddWithValue("@Role", role);
            int newUserId = Convert.ToInt32(cmd.ExecuteScalar());

            string profileTable = role == "Seller" ? "seller_tbl" : "buyer_tbl";
            cmd = new SqlCommand("INSERT INTO " + profileTable + " (User_Id, FullName, Mobile, City) VALUES (@UserId, @FullName, @Mobile, @City)", con);
            cmd.Parameters.AddWithValue("@UserId", newUserId);
            cmd.Parameters.AddWithValue("@FullName", name);
            cmd.Parameters.AddWithValue("@Mobile", mobile);
            cmd.Parameters.AddWithValue("@City", city);
            cmd.ExecuteNonQuery();

            con.Close();
            clear();

            ClientScript.RegisterStartupScript(GetType(), "regOk", "alert('Registration Successful! Please Sign In.'); window.location='Login.aspx';", true);
        }
    }
}
