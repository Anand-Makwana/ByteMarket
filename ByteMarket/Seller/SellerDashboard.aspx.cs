using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ByteMarket
{
    public partial class SellerDashboard : Page
    {
        SqlConnection con;
        SqlCommand cmd;
        SqlDataAdapter da;
        DataSet ds;
        string s = ConfigurationManager.ConnectionStrings["dbstring"].ConnectionString;

        public string SellerName = "";
        public string SellerEmail = "";
        public string SellerAvatar = "SE";

        public decimal TotalRevenue = 0;
        public int UnitsSold = 0;
        public decimal PendingPayout = 0;
        public int MyProductsCount = 0;

        void getcon()
        {
            con = new SqlConnection(s);
            con.Open();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["uid"] == null || Session["role"] == null || !Session["role"].ToString().Trim().Equals("Seller", StringComparison.OrdinalIgnoreCase))
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                getcon();
                DatabaseSetup.EnsureFeatureTables(con);
                con.Close();

                loadsellerprofile();
                loadsellermetrics();
                loadcategorydropdown();
                loadmyproducts();
                loadsalesorders();
                loadpayouts();
            }
        }

        void loadsellerprofile()
        {
            if (!int.TryParse(Session["uid"].ToString(), out int uid)) return;

            try
            {
                getcon();
                cmd = new SqlCommand("SELECT u.Email, s.FullName FROM user_tbl u LEFT JOIN seller_tbl s ON u.User_Id = s.User_Id WHERE u.User_Id = @Uid", con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    SellerEmail = dr["Email"].ToString();
                    SellerName = dr["FullName"] != DBNull.Value ? dr["FullName"].ToString() : "Seller";

                    if (!string.IsNullOrWhiteSpace(SellerName))
                    {
                        string[] parts = SellerName.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length > 1)
                            SellerAvatar = ("" + parts[0][0] + parts[parts.Length - 1][0]).ToUpper();
                        else if (parts.Length == 1)
                            SellerAvatar = parts[0].Substring(0, Math.Min(2, parts[0].Length)).ToUpper();
                    }
                }

                dr.Close();
                con.Close();
            }
            catch
            {
            }
        }

        void loadsellermetrics()
        {
            if (!int.TryParse(Session["uid"].ToString(), out int uid)) return;

            try
            {
                getcon();

                cmd = new SqlCommand("SELECT COUNT(*) FROM products_tbl WHERE Seller_Id = @Uid", con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                MyProductsCount = Convert.ToInt32(cmd.ExecuteScalar());

                string salesQuery = "SELECT ISNULL(SUM(o.Quantity), 0) AS Units, ISNULL(SUM(o.Price * o.Quantity), 0) AS Revenue " +
                                    "FROM orders_tbl o INNER JOIN products_tbl p ON o.Product_Id = p.Product_Id WHERE p.Seller_Id = @Uid";
                cmd = new SqlCommand(salesQuery, con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    UnitsSold = Convert.ToInt32(dr["Units"]);
                    TotalRevenue = Convert.ToDecimal(dr["Revenue"]) * 0.85m;
                }
                dr.Close();

                cmd = new SqlCommand("SELECT ISNULL(SUM(Amount), 0) FROM payouts_tbl WHERE Seller_Id = @Uid AND Status IN ('Pending', 'Paid')", con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                decimal claimed = Convert.ToDecimal(cmd.ExecuteScalar());
                PendingPayout = Math.Max(0, TotalRevenue - claimed);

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

                if (ds.Tables[0].Rows.Count > 0)
                {
                    ddlCategory.Items.Clear();
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        string name = row["CategoryName"].ToString();
                        ddlCategory.Items.Add(new ListItem(name, name));
                    }
                }
            }
            catch
            {
            }
        }

        void loadpayouts()
        {
            if (!int.TryParse(Session["uid"].ToString(), out int uid)) return;

            try
            {
                getcon();
                cmd = new SqlCommand("SELECT * FROM payouts_tbl WHERE Seller_Id = @Uid ORDER BY Payout_Id DESC", con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                con.Close();

                rptSellerPayouts.DataSource = ds;
                rptSellerPayouts.DataBind();
            }
            catch
            {
            }
        }

        void loadmyproducts()
        {
            if (!int.TryParse(Session["uid"].ToString(), out int uid)) return;

            try
            {
                getcon();
                cmd = new SqlCommand("SELECT * FROM products_tbl WHERE Seller_Id = @Uid ORDER BY Product_Id DESC", con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                con.Close();

                rptOverviewProducts.DataSource = ds;
                rptOverviewProducts.DataBind();

                rptMyProducts.DataSource = ds;
                rptMyProducts.DataBind();
            }
            catch
            {
            }
        }

        void loadsalesorders()
        {
            if (!int.TryParse(Session["uid"].ToString(), out int uid)) return;

            try
            {
                getcon();
                string query = "SELECT o.Order_Id, o.Title, o.Price, o.Quantity, (o.Price * o.Quantity) AS GrossPrice, " +
                               "(o.Price * o.Quantity * 0.85) AS Royalty, o.OrderDate, ISNULL(b.FullName, u.Email) AS CustomerName " +
                               "FROM orders_tbl o INNER JOIN products_tbl p ON o.Product_Id = p.Product_Id " +
                               "INNER JOIN user_tbl u ON o.User_Id = u.User_Id " +
                               "LEFT JOIN buyer_tbl b ON u.User_Id = b.User_Id " +
                               "WHERE p.Seller_Id = @Uid ORDER BY o.Order_Id DESC";

                cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                con.Close();

                rptOverviewSales.DataSource = ds;
                rptOverviewSales.DataBind();

                rptSalesOrders.DataSource = ds;
                rptSalesOrders.DataBind();
            }
            catch
            {
            }
        }

        protected void btnPublishProduct_Click(object sender, EventArgs e)
        {
            string title = txtProdTitle.Text.Trim();
            string priceText = txtProdPrice.Text.Trim();

            if (string.IsNullOrEmpty(title) || !decimal.TryParse(priceText, out decimal price) || price <= 0)
            {
                lblSellerMsg.Text = "Please enter a valid Product Title and Selling Price.";
                lblSellerMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            if (!int.TryParse(Session["uid"].ToString(), out int uid)) return;

            try
            {
                getcon();
                cmd = new SqlCommand("INSERT INTO products_tbl (Seller_Id, Title, Category, Price, Status, CreatedAt, Description) VALUES (@SellerId, @Title, @Category, @Price, 'Approved', GETDATE(), @Description)", con);
                cmd.Parameters.AddWithValue("@SellerId", uid);
                cmd.Parameters.AddWithValue("@Title", title);
                cmd.Parameters.AddWithValue("@Category", ddlCategory.SelectedValue);
                cmd.Parameters.AddWithValue("@Price", price);
                cmd.Parameters.AddWithValue("@Description", txtProdDesc.Text.Trim());
                cmd.ExecuteNonQuery();
                con.Close();

                lblSellerMsg.Text = "Product published successfully to the marketplace!";
                lblSellerMsg.ForeColor = System.Drawing.Color.Green;

                txtProdTitle.Text = "";
                txtProdPrice.Text = "29.00";
                txtProdDesc.Text = "";

                loadsellermetrics();
                loadmyproducts();
            }
            catch
            {
                lblSellerMsg.Text = "Error publishing product. Please check your inputs.";
                lblSellerMsg.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void rptMyProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "DeleteProd") return;
            if (!int.TryParse(e.CommandArgument.ToString(), out int prodId)) return;
            if (!int.TryParse(Session["uid"].ToString(), out int uid)) return;

            try
            {
                getcon();
                cmd = new SqlCommand("DELETE FROM products_tbl WHERE Product_Id = @Pid AND Seller_Id = @Uid", con);
                cmd.Parameters.AddWithValue("@Pid", prodId);
                cmd.Parameters.AddWithValue("@Uid", uid);
                int rows = cmd.ExecuteNonQuery();
                con.Close();

                if (rows > 0)
                {
                    lblSellerMsg.Text = "Product #" + prodId + " deleted successfully.";
                    lblSellerMsg.ForeColor = System.Drawing.Color.Green;
                }
                else
                {
                    lblSellerMsg.Text = "Product could not be deleted.";
                    lblSellerMsg.ForeColor = System.Drawing.Color.Red;
                }

                loadsellermetrics();
                loadmyproducts();
            }
            catch
            {
                lblSellerMsg.Text = "Error deleting product.";
                lblSellerMsg.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void btnRequestPayout_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(Session["uid"].ToString(), out int uid)) return;

            loadsellermetrics();

            if (PendingPayout <= 0)
            {
                lblSellerMsg.Text = "No available balance to withdraw right now.";
                lblSellerMsg.ForeColor = System.Drawing.Color.Red;
                loadpayouts();
                return;
            }

            try
            {
                getcon();
                cmd = new SqlCommand("INSERT INTO payouts_tbl (Seller_Id, Amount, Status) VALUES (@Uid, @Amount, 'Pending')", con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                cmd.Parameters.AddWithValue("@Amount", PendingPayout);
                cmd.ExecuteNonQuery();
                con.Close();

                lblSellerMsg.Text = "Payout request of $" + PendingPayout.ToString("N2") + " submitted for admin approval!";
                lblSellerMsg.ForeColor = System.Drawing.Color.Green;

                loadsellermetrics();
                loadpayouts();
            }
            catch
            {
                lblSellerMsg.Text = "Unable to submit payout request.";
                lblSellerMsg.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
