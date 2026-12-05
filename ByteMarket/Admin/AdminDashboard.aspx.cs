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
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataSet ds;
        string s = ConfigurationManager.ConnectionStrings["dbstring"].ConnectionString;

        public decimal TotalGMV = 0;
        public decimal PlatformFee = 0;
        public int RegisteredUsersCount = 0;
        public int LiveProductsCount = 0;
        public int PendingApprovalsCount = 0;

        void getcon()
        {
            con = new SqlConnection(s);
            con.Open();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["uid"] == null || Session["role"] == null || !Session["role"].ToString().Trim().Equals("Admin", StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                getcon();
                DatabaseSetup.EnsureFeatureTables(con);
                con.Close();

                loadmetrics();
                loadmoderationqueue();
                loadcategorydropdown();
                loadcategories();
                loadusers();
                loadorders();
                loadcoupons();
                loadpayouts();
            }
        }

        void loadmetrics()
        {
            try
            {
                getcon();

                cmd = new SqlCommand("SELECT ISNULL(SUM(Price * Quantity), 0) FROM orders_tbl", con);
                TotalGMV = Convert.ToDecimal(cmd.ExecuteScalar());
                PlatformFee = TotalGMV * 0.15m;

                cmd = new SqlCommand("SELECT COUNT(*) FROM user_tbl", con);
                RegisteredUsersCount = Convert.ToInt32(cmd.ExecuteScalar());

                cmd = new SqlCommand("SELECT COUNT(*) FROM products_tbl WHERE Status='Approved'", con);
                LiveProductsCount = Convert.ToInt32(cmd.ExecuteScalar());

                cmd = new SqlCommand("SELECT COUNT(*) FROM products_tbl WHERE Status='Pending'", con);
                PendingApprovalsCount = Convert.ToInt32(cmd.ExecuteScalar());

                con.Close();
            }
            catch
            {
            }
        }

        void loadmoderationqueue()
        {
            try
            {
                getcon();

                da = new SqlDataAdapter("SELECT * FROM products_tbl ORDER BY Product_Id DESC", con);
                ds = new DataSet();
                da.Fill(ds);
                rptModeration.DataSource = ds;
                rptModeration.DataBind();

                da = new SqlDataAdapter("SELECT * FROM products_tbl ORDER BY CASE WHEN Status = 'Pending' THEN 0 ELSE 1 END, Product_Id DESC", con);
                ds = new DataSet();
                da.Fill(ds);
                rptApprovalQueue.DataSource = ds;
                rptApprovalQueue.DataBind();

                con.Close();
            }
            catch
            {
            }
        }

        void loadcategorydropdown()
        {
            try
            {
                getcon();
                da = new SqlDataAdapter("SELECT CategoryName FROM categories_tbl ORDER BY CategoryName", con);
                ds = new DataSet();
                da.Fill(ds);
                con.Close();

                ddlAdminCategory.Items.Clear();
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    string name = row["CategoryName"].ToString();
                    ddlAdminCategory.Items.Add(new ListItem(name, name));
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
                getcon();
                string q = "SELECT c.Category_Id, c.CategoryName, COUNT(p.Product_Id) AS TotalProducts, ISNULL(SUM(p.Price), 0) AS TotalValue " +
                           "FROM categories_tbl c LEFT JOIN products_tbl p ON c.CategoryName = p.Category " +
                           "GROUP BY c.Category_Id, c.CategoryName ORDER BY c.CategoryName";
                da = new SqlDataAdapter(q, con);
                ds = new DataSet();
                da.Fill(ds);
                con.Close();

                rptCategories.DataSource = ds;
                rptCategories.DataBind();
            }
            catch
            {
            }
        }

        void loadcoupons()
        {
            try
            {
                getcon();
                da = new SqlDataAdapter("SELECT * FROM coupons_tbl ORDER BY Coupon_Id DESC", con);
                ds = new DataSet();
                da.Fill(ds);
                con.Close();

                rptCoupons.DataSource = ds;
                rptCoupons.DataBind();
            }
            catch
            {
            }
        }

        void loadpayouts()
        {
            try
            {
                getcon();
                string q = "SELECT py.Payout_Id, py.Amount, py.Status, py.RequestedAt, u.Email, ISNULL(s.FullName, u.Email) AS SellerName " +
                           "FROM payouts_tbl py INNER JOIN user_tbl u ON py.Seller_Id = u.User_Id " +
                           "LEFT JOIN seller_tbl s ON u.User_Id = s.User_Id " +
                           "ORDER BY CASE WHEN py.Status = 'Pending' THEN 0 ELSE 1 END, py.Payout_Id DESC";
                da = new SqlDataAdapter(q, con);
                ds = new DataSet();
                da.Fill(ds);
                con.Close();

                rptAdminPayouts.DataSource = ds;
                rptAdminPayouts.DataBind();
            }
            catch
            {
            }
        }

        void loadusers()
        {
            try
            {
                getcon();
                string q = "SELECT u.User_Id, u.Email, u.Role, " +
                           "ISNULL(b.FullName, ISNULL(s.FullName, 'Admin User')) AS FullName, " +
                           "ISNULL(b.City, ISNULL(s.City, 'Global')) AS City, " +
                           "ISNULL(b.Mobile, ISNULL(s.Mobile, '-')) AS Mobile " +
                           "FROM user_tbl u LEFT JOIN buyer_tbl b ON u.User_Id = b.User_Id " +
                           "LEFT JOIN seller_tbl s ON u.User_Id = s.User_Id ORDER BY u.User_Id DESC";
                da = new SqlDataAdapter(q, con);
                ds = new DataSet();
                da.Fill(ds);
                con.Close();

                rptUsers.DataSource = ds;
                rptUsers.DataBind();
            }
            catch
            {
            }
        }

        void loadorders()
        {
            try
            {
                getcon();
                string q = "SELECT o.Order_Id, o.Title, o.Category, o.Price, o.Quantity, (o.Price * o.Quantity) AS TotalPrice, " +
                           "(o.Price * o.Quantity * 0.15) AS Fee, o.OrderDate, o.Status, ISNULL(b.FullName, u.Email) AS BuyerName " +
                           "FROM orders_tbl o INNER JOIN user_tbl u ON o.User_Id = u.User_Id " +
                           "LEFT JOIN buyer_tbl b ON u.User_Id = b.User_Id ORDER BY o.Order_Id DESC";
                da = new SqlDataAdapter(q, con);
                ds = new DataSet();
                da.Fill(ds);
                con.Close();

                rptAdminOrders.DataSource = ds;
                rptAdminOrders.DataBind();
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
                getcon();
                cmd = new SqlCommand("UPDATE products_tbl SET Status = @Status WHERE Product_Id = @Pid", con);
                cmd.Parameters.AddWithValue("@Status", newStatus);
                cmd.Parameters.AddWithValue("@Pid", prodId);
                cmd.ExecuteNonQuery();
                con.Close();

                lblAdminMsg.Text = newStatus == "Approved" ? "Product #" + prodId + " approved successfully!" : "Product #" + prodId + " rejected.";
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

                getcon();
                cmd = new SqlCommand("INSERT INTO products_tbl (Seller_Id, Title, Category, Price, Status, CreatedAt, Description) VALUES (@SellerId, @Title, @Category, @Price, @Status, GETDATE(), @Description)", con);
                cmd.Parameters.AddWithValue("@SellerId", uid);
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Category", cat);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Status", status);
                cmd.Parameters.AddWithValue("@Description", desc);
                cmd.ExecuteNonQuery();
                con.Close();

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
                getcon();
                cmd = new SqlCommand("DELETE FROM user_tbl WHERE User_Id = @Uid", con);
                cmd.Parameters.AddWithValue("@Uid", userId);
                cmd.ExecuteNonQuery();
                con.Close();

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

        protected void btnAddCategory_Click(object sender, EventArgs e)
        {
            string catName = txtNewCategory.Text.Trim();
            if (string.IsNullOrEmpty(catName))
            {
                lblAdminMsg.Text = "Please enter a category name.";
                lblAdminMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                getcon();
                cmd = new SqlCommand("INSERT INTO categories_tbl (CategoryName) VALUES (@Name)", con);
                cmd.Parameters.AddWithValue("@Name", catName);
                cmd.ExecuteNonQuery();
                con.Close();

                txtNewCategory.Text = "";
                lblAdminMsg.Text = "Category \"" + catName + "\" added.";
                lblAdminMsg.ForeColor = System.Drawing.Color.Green;

                loadcategorydropdown();
                loadcategories();
            }
            catch
            {
                lblAdminMsg.Text = "Category already exists or could not be added.";
                lblAdminMsg.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void rptCategories_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "DeleteCategory") return;
            if (!int.TryParse(e.CommandArgument.ToString(), out int catId)) return;

            try
            {
                getcon();
                cmd = new SqlCommand("DELETE FROM categories_tbl WHERE Category_Id = @Cid", con);
                cmd.Parameters.AddWithValue("@Cid", catId);
                cmd.ExecuteNonQuery();
                con.Close();

                lblAdminMsg.Text = "Category deleted.";
                lblAdminMsg.ForeColor = System.Drawing.Color.Green;

                loadcategorydropdown();
                loadcategories();
            }
            catch
            {
                lblAdminMsg.Text = "Error deleting category.";
                lblAdminMsg.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnAddCoupon_Click(object sender, EventArgs e)
        {
            string code = txtCouponCode.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(code) || !int.TryParse(txtDiscountPercent.Text.Trim(), out int percent) || percent <= 0 || percent > 90)
            {
                lblAdminMsg.Text = "Enter a valid promo code and discount between 1% and 90%.";
                lblAdminMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            DateTime? expiry = null;
            if (DateTime.TryParse(txtCouponExpiry.Text.Trim(), out DateTime parsedDate))
                expiry = parsedDate;

            try
            {
                getcon();
                cmd = new SqlCommand("INSERT INTO coupons_tbl (Code, DiscountPercent, IsActive, ExpiryDate) VALUES (@Code, @Discount, 1, @Expiry)", con);
                cmd.Parameters.AddWithValue("@Code", code);
                cmd.Parameters.AddWithValue("@Discount", percent);
                cmd.Parameters.AddWithValue("@Expiry", expiry.HasValue ? (object)expiry.Value : DBNull.Value);
                cmd.ExecuteNonQuery();
                con.Close();

                txtCouponCode.Text = "";
                txtDiscountPercent.Text = "20";
                txtCouponExpiry.Text = "";
                lblAdminMsg.Text = "Promo code \"" + code + "\" created.";
                lblAdminMsg.ForeColor = System.Drawing.Color.Green;

                loadcoupons();
            }
            catch
            {
                lblAdminMsg.Text = "Promo code already exists or could not be created.";
                lblAdminMsg.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void rptCoupons_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int couponId)) return;

            try
            {
                getcon();

                if (e.CommandName == "ToggleCoupon")
                {
                    cmd = new SqlCommand("UPDATE coupons_tbl SET IsActive = CASE WHEN IsActive = 1 THEN 0 ELSE 1 END WHERE Coupon_Id = @Id", con);
                    cmd.Parameters.AddWithValue("@Id", couponId);
                    cmd.ExecuteNonQuery();
                }
                else if (e.CommandName == "DeleteCoupon")
                {
                    cmd = new SqlCommand("DELETE FROM coupons_tbl WHERE Coupon_Id = @Id", con);
                    cmd.Parameters.AddWithValue("@Id", couponId);
                    cmd.ExecuteNonQuery();
                }

                con.Close();
                loadcoupons();
            }
            catch
            {
                lblAdminMsg.Text = "Error updating promo code.";
                lblAdminMsg.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void rptAdminPayouts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!int.TryParse(e.CommandArgument.ToString(), out int payoutId)) return;

            string newStatus = e.CommandName == "PayPayout" ? "Paid" : (e.CommandName == "RejectPayout" ? "Rejected" : null);
            if (newStatus == null) return;

            try
            {
                string sql = newStatus == "Paid"
                    ? "UPDATE payouts_tbl SET Status = 'Paid', PaidAt = GETDATE() WHERE Payout_Id = @Id"
                    : "UPDATE payouts_tbl SET Status = 'Rejected' WHERE Payout_Id = @Id";

                getcon();
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@Id", payoutId);
                cmd.ExecuteNonQuery();
                con.Close();

                lblAdminMsg.Text = "Payout #" + payoutId + " marked as " + newStatus + ".";
                lblAdminMsg.ForeColor = newStatus == "Paid" ? System.Drawing.Color.Green : System.Drawing.Color.Red;
                loadpayouts();
            }
            catch
            {
                lblAdminMsg.Text = "Unable to update payout status.";
                lblAdminMsg.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
