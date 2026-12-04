using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ByteMarket
{
    public partial class AdminDashboard : Page
    {
        string s = ConfigurationManager.ConnectionStrings["dbstring"].ConnectionString;

        public decimal TotalGMV = 0;
        public decimal PlatformFee = 0;
        public int RegisteredUsersCount = 0;
        public int LiveProductsCount = 0;
        public int PendingApprovalsCount = 0;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["uid"] == null || Session["role"] == null || !Session["role"].ToString().Trim().Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                loadmetrics();
                loadmoderationqueue();
                loadcategories();
                loadusers();
                loadorders();
            }
        }

        void loadmetrics()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(s))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(Price * Quantity), 0) FROM orders_tbl", con))
                    {
                        TotalGMV = Convert.ToDecimal(cmd.ExecuteScalar());
                        PlatformFee = TotalGMV * 0.15m;
                    }

                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM user_tbl", con))
                    {
                        RegisteredUsersCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM products_tbl WHERE Status='Approved'", con))
                    {
                        LiveProductsCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }

                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM products_tbl WHERE Status='Pending'", con))
                    {
                        PendingApprovalsCount = Convert.ToInt32(cmd.ExecuteScalar());
                    }
                }
            }
            catch
            {
            }
        }

        void loadmoderationqueue()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(s))
                {
                    SqlDataAdapter daOverview = new SqlDataAdapter("SELECT * FROM products_tbl ORDER BY Product_Id DESC", con);
                    DataTable dtOverview = new DataTable();
                    daOverview.Fill(dtOverview);
                    rptModeration.DataSource = dtOverview;
                    rptModeration.DataBind();

                    string queueQuery = "SELECT * FROM products_tbl ORDER BY CASE WHEN Status = 'Pending' THEN 0 ELSE 1 END, Product_Id DESC";
                    SqlDataAdapter daQueue = new SqlDataAdapter(queueQuery, con);
                    DataTable dtQueue = new DataTable();
                    daQueue.Fill(dtQueue);
                    rptApprovalQueue.DataSource = dtQueue;
                    rptApprovalQueue.DataBind();
                }
            }
            catch
            {
            }
        }

        void loadcategories()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(s))
                {
                    string q = "SELECT Category, COUNT(*) as TotalProducts, SUM(Price) as TotalValue FROM products_tbl GROUP BY Category";
                    SqlDataAdapter da = new SqlDataAdapter(q, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    rptCategories.DataSource = dt;
                    rptCategories.DataBind();
                }
            }
            catch
            {
            }
        }

        void loadusers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(s))
                {
                    string q = @"SELECT u.User_Id, u.Email, u.Role,
                                        ISNULL(b.FullName, ISNULL(s.FullName, 'Admin User')) AS FullName,
                                        ISNULL(b.City, ISNULL(s.City, 'Global')) AS City,
                                        ISNULL(b.Mobile, ISNULL(s.Mobile, '-')) AS Mobile
                                 FROM user_tbl u
                                 LEFT JOIN buyer_tbl b ON u.User_Id = b.User_Id
                                 LEFT JOIN seller_tbl s ON u.User_Id = s.User_Id
                                 ORDER BY u.User_Id DESC";

                    SqlDataAdapter da = new SqlDataAdapter(q, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    rptUsers.DataSource = dt;
                    rptUsers.DataBind();
                }
            }
            catch
            {
            }
        }

        void loadorders()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(s))
                {
                    string q = @"SELECT o.Order_Id, o.Title, o.Category, o.Price, o.Quantity,
                                        (o.Price * o.Quantity) AS TotalPrice,
                                        (o.Price * o.Quantity * 0.15) AS Fee,
                                        o.OrderDate, o.Status,
                                        ISNULL(b.FullName, u.Email) AS BuyerName
                                 FROM orders_tbl o
                                 INNER JOIN user_tbl u ON o.User_Id = u.User_Id
                                 LEFT JOIN buyer_tbl b ON u.User_Id = b.User_Id
                                 ORDER BY o.Order_Id DESC";

                    SqlDataAdapter da = new SqlDataAdapter(q, con);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    rptAdminOrders.DataSource = dt;
                    rptAdminOrders.DataBind();
                }
            }
            catch
            {
            }
        }

        protected void rptModeration_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int prodId)) return;

            string newStatus = e.CommandName == "Approve" ? "Approved" : (e.CommandName == "Reject" ? "Rejected" : null);
            if (newStatus == null) return;

            try
            {
                using (SqlConnection con = new SqlConnection(s))
                using (SqlCommand cmd = new SqlCommand("UPDATE products_tbl SET Status = @Status WHERE Product_Id = @Pid", con))
                {
                    cmd.Parameters.AddWithValue("@Status", newStatus);
                    cmd.Parameters.AddWithValue("@Pid", prodId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                lblAdminMsg.Text = newStatus == "Approved"
                    ? "Product #" + prodId + " approved successfully!"
                    : "Product #" + prodId + " rejected.";
                lblAdminMsg.ForeColor = newStatus == "Approved" ? System.Drawing.Color.Green : System.Drawing.Color.Red;

                loadmetrics();
                loadmoderationqueue();
                loadcategories();
            }
            catch
            {
                lblAdminMsg.Text = "Unable to update product status.";
                lblAdminMsg.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnAdminAddProduct_Click(object sender, EventArgs e)
        {
            string title = txtAdminProdTitle.Text.Trim();
            string priceText = txtAdminProdPrice.Text.Trim();

            if (string.IsNullOrEmpty(title) || !decimal.TryParse(priceText, out decimal price) || price <= 0)
            {
                lblAdminMsg.Text = "Please enter a valid Product Title and Selling Price.";
                lblAdminMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (!int.TryParse(Session["uid"].ToString(), out int uid)) return;

            try
            {
                string cat = ddlAdminCategory.SelectedValue;
                string status = ddlAdminProdStatus.SelectedValue;
                string desc = txtAdminProdDesc.Text.Trim();

                string query = @"INSERT INTO products_tbl (Seller_Id, Title, Category, Price, Status, CreatedAt, Description)
                                 VALUES (@SellerId, @Title, @Category, @Price, @Status, GETDATE(), @Description)";

                using (SqlConnection con = new SqlConnection(s))
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.AddWithValue("@SellerId", uid);
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@Category", cat);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.Parameters.AddWithValue("@Status", status);
                    cmd.Parameters.AddWithValue("@Description", desc);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                lblAdminMsg.Text = "Product \"" + title + "\" added successfully (" + status + ")!";
                lblAdminMsg.ForeColor = System.Drawing.Color.Green;

                txtAdminProdTitle.Text = "";
                txtAdminProdPrice.Text = "29.00";
                txtAdminProdDesc.Text = "";

                loadmetrics();
                loadmoderationqueue();
                loadcategories();
            }
            catch
            {
                lblAdminMsg.Text = "Error adding product. Please check the title and price.";
                lblAdminMsg.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "DeleteUser") return;
            if (!int.TryParse(e.CommandArgument.ToString(), out int userId)) return;

            if (userId.ToString() == Session["uid"].ToString())
            {
                lblAdminMsg.Text = "Cannot delete the currently logged in administrator!";
                lblAdminMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(s))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM user_tbl WHERE User_Id = @Uid", con))
                {
                    cmd.Parameters.AddWithValue("@Uid", userId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                lblAdminMsg.Text = "User account #" + userId + " deleted.";
                lblAdminMsg.ForeColor = System.Drawing.Color.Green;

                loadmetrics();
                loadusers();
            }
            catch
            {
                lblAdminMsg.Text = "Error deleting user account.";
                lblAdminMsg.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
