using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace ByteMarket
{
    public partial class BuyerDashboard : Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataSet ds;
        string s = ConfigurationManager.ConnectionStrings["dbstring"].ConnectionString;

        public string BuyerName = "";
        public string BuyerEmail = "";
        public string BuyerAvatar = "AR";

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
                fillbuyerprofile();
            }
        }

        void fillbuyerprofile()
        {
            try
            {
                getcon();
                string uid = Session["uid"].ToString();

                string q = "SELECT u.Email, b.FullName, b.Mobile, b.City " +
                           "FROM user_tbl u " +
                           "LEFT JOIN buyer_tbl b ON u.User_Id = b.User_Id " +
                           "WHERE u.User_Id = " + uid;

                da = new SqlDataAdapter(q, con);
                ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    BuyerEmail = ds.Tables[0].Rows[0]["Email"].ToString();
                    BuyerName = ds.Tables[0].Rows[0]["FullName"].ToString();

                    txtBuyerEmail.Text = BuyerEmail;
                    txtBuyerName.Text = BuyerName;
                    txtBuyerMobile.Text = ds.Tables[0].Rows[0]["Mobile"].ToString();
                    txtBuyerCity.Text = ds.Tables[0].Rows[0]["City"].ToString();

                    if (!string.IsNullOrEmpty(BuyerName))
                    {
                        string[] parts = BuyerName.Trim().Split(' ');
                        if (parts.Length > 1)
                        {
                            BuyerAvatar = ("" + parts[0][0] + parts[parts.Length - 1][0]).ToUpper();
                        }
                        else if (parts.Length == 1 && parts[0].Length > 0)
                        {
                            BuyerAvatar = BuyerName.Substring(0, Math.Min(2, BuyerName.Length)).ToUpper();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblProfileMsg.Text = "Error loading profile.";
                lblProfileMsg.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            try
            {
                getcon();
                string uid = Session["uid"].ToString();

                // Check if buyer row exists
                cmd = new SqlCommand("SELECT COUNT(*) FROM buyer_tbl WHERE User_Id=" + uid, con);
                int count = Convert.ToInt32(cmd.ExecuteScalar());

                if (count > 0)
                {
                    cmd = new SqlCommand("UPDATE buyer_tbl SET FullName='" + txtBuyerName.Text.Trim() + "', Mobile='" + txtBuyerMobile.Text.Trim() + "', City='" + txtBuyerCity.Text.Trim() + "' WHERE User_Id=" + uid, con);
                    cmd.ExecuteNonQuery();
                }
                else
                {
                    cmd = new SqlCommand("INSERT INTO buyer_tbl (User_Id, FullName, Mobile, City) VALUES (" + uid + ", '" + txtBuyerName.Text.Trim() + "', '" + txtBuyerMobile.Text.Trim() + "', '" + txtBuyerCity.Text.Trim() + "')", con);
                    cmd.ExecuteNonQuery();
                }

                Session["user"] = txtBuyerName.Text.Trim();

                lblProfileMsg.Text = "Profile updated successfully!";
                lblProfileMsg.ForeColor = System.Drawing.Color.Green;

                fillbuyerprofile();
            }
            catch (Exception ex)
            {
                lblProfileMsg.Text = "Unable to update profile. Please try again.";
                lblProfileMsg.ForeColor = System.Drawing.Color.Red;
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
