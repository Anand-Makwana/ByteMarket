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

        public int CompletedOrdersCount = 0;
        public decimal TotalInvested = 0;
        public int ActiveDownloadsCount = 0;

        void getcon()
        {
            con = new SqlConnection(s);
            con.Open();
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
                fillordersandstats();
            }
        }

        void fillbuyerprofile()
        {
            if (!int.TryParse(Session["uid"].ToString(), out int uid)) return;

            try
            {
                getcon();
                cmd = new SqlCommand("SELECT u.Email, b.FullName, b.Mobile, b.City FROM user_tbl u LEFT JOIN buyer_tbl b ON u.User_Id = b.User_Id WHERE u.User_Id = @Uid", con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    BuyerEmail = dr["Email"].ToString();
                    BuyerName = dr["FullName"] != DBNull.Value ? dr["FullName"].ToString() : "Buyer";

                    txtBuyerEmail.Text = BuyerEmail;
                    txtBuyerName.Text = BuyerName;
                    txtBuyerMobile.Text = dr["Mobile"] != DBNull.Value ? dr["Mobile"].ToString() : "";
                    txtBuyerCity.Text = dr["City"] != DBNull.Value ? dr["City"].ToString() : "";

                    if (!string.IsNullOrWhiteSpace(BuyerName))
                    {
                        string[] parts = BuyerName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length > 1)
                            BuyerAvatar = ("" + parts[0][0] + parts[parts.Length - 1][0]).ToUpper();
                        else if (parts.Length == 1)
                            BuyerAvatar = parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
                    }
                }

                dr.Close();
                con.Close();
            }
            catch
            {
                lblProfileMsg.Text = "Error loading profile.";
                lblProfileMsg.ForeColor = System.Drawing.Color.Red;
            }
        }

        void fillordersandstats()
        {
            if (!int.TryParse(Session["uid"].ToString(), out int uid)) return;

            try
            {
                getcon();

                cmd = new SqlCommand("SELECT COUNT(*) AS OrderCount, ISNULL(SUM(Price * Quantity), 0) AS TotalAmount FROM orders_tbl WHERE User_Id = @Uid", con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    CompletedOrdersCount = Convert.ToInt32(dr["OrderCount"]);
                    TotalInvested = Convert.ToDecimal(dr["TotalAmount"]);
                    ActiveDownloadsCount = CompletedOrdersCount;
                }
                dr.Close();

                cmd = new SqlCommand("SELECT * FROM orders_tbl WHERE User_Id = @Uid ORDER BY Order_Id DESC", con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                con.Close();

                bool hasOrders = ds.Tables[0].Rows.Count > 0;

                rptOrders.DataSource = ds;
                rptOrders.DataBind();
                pnlNoOrders.Visible = !hasOrders;

                rptFullOrders.DataSource = ds;
                rptFullOrders.DataBind();
                pnlNoFullOrders.Visible = !hasOrders;

                rptOverviewDownloads.DataSource = ds;
                rptOverviewDownloads.DataBind();
                pnlNoDownloads.Visible = !hasOrders;

                rptFullDownloads.DataSource = ds;
                rptFullDownloads.DataBind();
                pnlNoFullDownloads.Visible = !hasOrders;
            }
            catch
            {
            }
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            string name = txtBuyerName.Text.Trim();
            string mobile = string.IsNullOrEmpty(txtBuyerMobile.Text.Trim()) ? "-" : txtBuyerMobile.Text.Trim();
            string city = string.IsNullOrEmpty(txtBuyerCity.Text.Trim()) ? "-" : txtBuyerCity.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                lblProfileMsg.Text = "Full Name cannot be empty.";
                lblProfileMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (!int.TryParse(Session["uid"].ToString(), out int uid)) return;

            try
            {
                getcon();

                cmd = new SqlCommand("SELECT COUNT(*) FROM buyer_tbl WHERE User_Id = @Uid", con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                int count = Convert.ToInt32(cmd.ExecuteScalar());

                string sql = count > 0
                    ? "UPDATE buyer_tbl SET FullName = @Name, Mobile = @Mobile, City = @City WHERE User_Id = @Uid"
                    : "INSERT INTO buyer_tbl (User_Id, FullName, Mobile, City) VALUES (@Uid, @Name, @Mobile, @City)";

                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                cmd.Parameters.AddWithValue("@Name", name);
                cmd.Parameters.AddWithValue("@Mobile", mobile);
                cmd.Parameters.AddWithValue("@City", city);
                cmd.ExecuteNonQuery();
                con.Close();

                Session["user"] = name;
                lblProfileMsg.Text = "Profile updated successfully!";
                lblProfileMsg.ForeColor = System.Drawing.Color.Green;

                fillbuyerprofile();
                fillordersandstats();
            }
            catch
            {
                lblProfileMsg.Text = "Unable to update profile. Please try again.";
                lblProfileMsg.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
