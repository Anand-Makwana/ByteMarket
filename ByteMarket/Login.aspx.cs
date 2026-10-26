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

                    // Fetch FullName from respective role table (buyer_tbl or seller_tbl)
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
