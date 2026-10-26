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
        SqlDataAdapter da;
        DataSet ds;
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
            getcon();
        }

        protected void btnreg_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtregname.Text) && !string.IsNullOrEmpty(txtregemail.Text) && !string.IsNullOrEmpty(txtregpass.Text))
            {
                getcon();

                // Check if email already registered in user_tbl
                cmd = new SqlCommand("SELECT COUNT(*) FROM user_tbl WHERE Email='" + txtregemail.Text.Trim() + "'", con);
                int exist = Convert.ToInt32(cmd.ExecuteScalar());

                if (exist > 0)
                {
                    Response.Write("<script>alert('Email already registered! Please sign in.');</script>");
                    return;
                }

                // 1. Insert into normalized user_tbl (Credentials & Role only)
                string qryUser = "INSERT INTO user_tbl(Email, Password, Role) VALUES('" 
                    + txtregemail.Text.Trim() + "', '" 
                    + txtregpass.Text.Trim() + "', '" 
                    + ddlrole.SelectedValue + "'); SELECT SCOPE_IDENTITY();";

                cmd = new SqlCommand(qryUser, con);
                int newUserId = Convert.ToInt32(cmd.ExecuteScalar());

                // 2. Insert profile details into respective role table (buyer_tbl or seller_tbl)
                string mobile = string.IsNullOrEmpty(txtregmobile.Text) ? "-" : txtregmobile.Text.Trim();
                string city = string.IsNullOrEmpty(txtregcity.Text) ? "-" : txtregcity.Text.Trim();

                if (ddlrole.SelectedValue == "Buyer")
                {
                    string qryBuyer = "INSERT INTO buyer_tbl(User_Id, FullName, Mobile, City) VALUES(" 
                        + newUserId + ", '" 
                        + txtregname.Text.Trim() + "', '" 
                        + mobile + "', '" 
                        + city + "')";

                    cmd = new SqlCommand(qryBuyer, con);
                    cmd.ExecuteNonQuery();
                }
                else if (ddlrole.SelectedValue == "Seller")
                {
                    string qrySeller = "INSERT INTO seller_tbl(User_Id, FullName, Mobile, City) VALUES(" 
                        + newUserId + ", '" 
                        + txtregname.Text.Trim() + "', '" 
                        + mobile + "', '" 
                        + city + "')";

                    cmd = new SqlCommand(qrySeller, con);
                    cmd.ExecuteNonQuery();
                }

                // Clear input fields
                txtregname.Text = "";
                txtregemail.Text = "";
                txtregpass.Text = "";
                txtregmobile.Text = "";
                txtregcity.Text = "";

                Response.Write("<script>alert('Registration Successful! Please Sign In.');</script>");
            }
            else
            {
                Response.Write("<script>alert('Please fill in Name, Email and Password.');</script>");
            }
        }

        protected void btnlogin_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txteml.Text) && !string.IsNullOrEmpty(txtpass.Text))
            {
                getcon();

                cmd = new SqlCommand("SELECT COUNT(*) FROM user_tbl WHERE Email='" + txteml.Text.Trim() + "' AND Password='" + txtpass.Text.Trim() + "'", con);
                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count > 0)
                {
                    // Fetch User_Id and Role from user_tbl
                    cmd = new SqlCommand("SELECT User_Id, Role FROM user_tbl WHERE Email='" + txteml.Text.Trim() + "' AND Password='" + txtpass.Text.Trim() + "'", con);
                    SqlDataReader dr = cmd.ExecuteReader();

                    string uid = "";
                    string role = "";

                    if (dr.Read())
                    {
                        uid = dr["User_Id"].ToString();
                        role = dr["Role"].ToString();
                    }
                    dr.Close();

                    // Fetch FullName from respective normalized table (buyer_tbl or seller_tbl)
                    string displayName = txteml.Text.Trim();

                    if (role == "Buyer")
                    {
                        cmd = new SqlCommand("SELECT FullName FROM buyer_tbl WHERE User_Id=" + uid, con);
                        object nameObj = cmd.ExecuteScalar();
                        if (nameObj != null) displayName = nameObj.ToString();
                    }
                    else if (role == "Seller")
                    {
                        cmd = new SqlCommand("SELECT FullName FROM seller_tbl WHERE User_Id=" + uid, con);
                        object nameObj = cmd.ExecuteScalar();
                        if (nameObj != null) displayName = nameObj.ToString();
                    }

                    Session["uid"] = uid;
                    Session["user"] = displayName;
                    Session["email"] = txteml.Text.Trim();
                    Session["role"] = role;

                    if (role == "Buyer")
                    {
                        Response.Redirect("User/BuyerDashboard.aspx");
                    }
                    else if (role == "Seller")
                    {
                        Response.Redirect("Seller/SellerDashboard.aspx");
                    }
                    else if (role == "Admin")
                    {
                        Response.Redirect("Admin/AdminDashboard.aspx");
                    }
                    else
                    {
                        Response.Redirect("User/BuyerDashboard.aspx");
                    }
                }
                else
                {
                    Response.Write("<script>alert('Invalid Email or Password');</script>");
                }
            }
            else
            {
                Response.Write("<script>alert('Please enter Email and Password');</script>");
            }
        }
    }
}
