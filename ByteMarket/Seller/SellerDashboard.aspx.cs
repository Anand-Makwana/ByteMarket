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
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["uid"] == null || Session["role"] == null || Session["role"].ToString() != "Seller")
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                loadsellerprofile();
                loadsellermetrics();
                loadmyproducts();
                loadsalesorders();
            }
        }

        void loadsellerprofile()
        {
            try
            {
                getcon();
                string uid = Session["uid"].ToString();

                string query = "SELECT u.Email, s.FullName, s.Mobile, s.City " +
                               "FROM user_tbl u " +
                               "LEFT JOIN seller_tbl s ON u.User_Id = s.User_Id " +
                               "WHERE u.User_Id = " + uid;

                cmd = new SqlCommand(query, con);
                SqlDataReader dr = cmd.ExecuteReader();

                if (dr.Read())
                {
                    SellerEmail = dr["Email"].ToString();
                    SellerName = dr["FullName"] != DBNull.Value ? dr["FullName"].ToString() : "Seller";

                    if (!string.IsNullOrEmpty(SellerName))
                    {
                        string[] parts = SellerName.Trim().Split(' ');
                        if (parts.Length > 1)
                        {
                            SellerAvatar = ("" + parts[0][0] + parts[parts.Length - 1][0]).ToUpper();
                        }
                        else if (parts.Length == 1 && parts[0].Length > 0)
                        {
                            SellerAvatar = SellerName.Substring(0, Math.Min(2, SellerName.Length)).ToUpper();
                        }
                    }
                }
                dr.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }

        void loadsellermetrics()
        {
            try
            {
                getcon();
                string uid = Session["uid"].ToString();

                // 1. Total products by this seller
                cmd = new SqlCommand("SELECT COUNT(*) FROM products_tbl WHERE Seller_Id=" + uid, con);
                MyProductsCount = Convert.ToInt32(cmd.ExecuteScalar());

                // 2. Sales and Revenue from orders_tbl
                cmd = new SqlCommand("SELECT ISNULL(SUM(Quantity), 0) AS Units, ISNULL(SUM(Price * Quantity), 0) AS Revenue FROM orders_tbl", con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    UnitsSold = Convert.ToInt32(dr["Units"]);
                    TotalRevenue = Convert.ToDecimal(dr["Revenue"]) * 0.85m; // 85% creator payout royalty
                    PendingPayout = TotalRevenue;
                }
                dr.Close();
            }
            catch (Exception)
            {
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }

        void loadmyproducts()
        {
            try
            {
                getcon();
                string uid = Session["uid"].ToString();

                // Show all products by this seller (or all products if seller uploaded initial catalog)
                string query = "SELECT * FROM products_tbl WHERE Seller_Id=" + uid + " OR Seller_Id=1 ORDER BY Product_Id DESC";
                da = new SqlDataAdapter(query, con);
                ds = new DataSet();
                da.Fill(ds);

                rptOverviewProducts.DataSource = ds;
                rptOverviewProducts.DataBind();

                rptMyProducts.DataSource = ds;
                rptMyProducts.DataBind();
            }
            catch (Exception)
            {
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }

        void loadsalesorders()
        {
            try
            {
                getcon();

                string q = "SELECT o.Order_Id, o.Title, o.Price, o.Quantity, (o.Price * o.Quantity) AS GrossPrice, " +
                           "(o.Price * o.Quantity * 0.85) AS Royalty, o.OrderDate, " +
                           "ISNULL(b.FullName, u.Email) AS CustomerName " +
                           "FROM orders_tbl o " +
                           "INNER JOIN user_tbl u ON o.User_Id = u.User_Id " +
                           "LEFT JOIN buyer_tbl b ON u.User_Id = b.User_Id " +
                           "ORDER BY o.Order_Id DESC";

                da = new SqlDataAdapter(q, con);
                ds = new DataSet();
                da.Fill(ds);

                rptOverviewSales.DataSource = ds;
                rptOverviewSales.DataBind();

                rptSalesOrders.DataSource = ds;
                rptSalesOrders.DataBind();
            }
            catch (Exception)
            {
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }

        protected void btnPublishProduct_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtProdTitle.Text) || string.IsNullOrEmpty(txtProdPrice.Text))
            {
                lblSellerMsg.Text = "Please enter Product Title and Selling Price.";
                lblSellerMsg.ForeColor = System.Drawing.Color.Red;
                return;
            }

            try
            {
                getcon();
                string uid = Session["uid"].ToString();
                string title = txtProdTitle.Text.Trim();
                string cat = ddlCategory.SelectedValue;
                decimal price = Convert.ToDecimal(txtProdPrice.Text.Trim());
                string desc = txtProdDesc.Text.Trim();

                string query = "INSERT INTO products_tbl (Seller_Id, Title, Category, Price, Status, CreatedAt, Description) " +
                               "VALUES (" + uid + ", '" + title.Replace("'", "''") + "', '" + cat.Replace("'", "''") + "', " + price + ", 'Approved', GETDATE(), '" + desc.Replace("'", "''") + "')";

                cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();

                lblSellerMsg.Text = "Product published successfully to the marketplace!";
                lblSellerMsg.ForeColor = System.Drawing.Color.Green;

                // Clear inputs
                txtProdTitle.Text = "";
                txtProdPrice.Text = "29.00";
                txtProdDesc.Text = "";

                loadsellermetrics();
                loadmyproducts();
            }
            catch (Exception)
            {
                lblSellerMsg.Text = "Error publishing product. Please check your inputs.";
                lblSellerMsg.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }

        protected void rptMyProducts_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteProd")
            {
                string prodId = e.CommandArgument.ToString();
                try
                {
                    getcon();
                    cmd = new SqlCommand("DELETE FROM products_tbl WHERE Product_Id=" + prodId, con);
                    cmd.ExecuteNonQuery();

                    lblSellerMsg.Text = "Product #" + prodId + " deleted successfully.";
                    lblSellerMsg.ForeColor = System.Drawing.Color.Green;

                    loadsellermetrics();
                    loadmyproducts();
                }
                catch (Exception)
                {
                    lblSellerMsg.Text = "Error deleting product.";
                    lblSellerMsg.ForeColor = System.Drawing.Color.Red;
                }
                finally
                {
                    if (con != null && con.State == ConnectionState.Open) con.Close();
                }
            }
        }
    }
}
