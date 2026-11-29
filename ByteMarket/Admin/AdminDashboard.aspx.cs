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
            if (con.State == ConnectionState.Closed)
            {
                con.Open();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["uid"] == null || Session["role"] == null || Session["role"].ToString() != "Admin")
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
                getcon();

                // 1. GMV and 15% Platform fee from orders_tbl
                cmd = new SqlCommand("SELECT ISNULL(SUM(Price * Quantity), 0) FROM orders_tbl", con);
                TotalGMV = Convert.ToDecimal(cmd.ExecuteScalar());
                PlatformFee = TotalGMV * 0.15m;

                // 2. Registered Users count from user_tbl
                cmd = new SqlCommand("SELECT COUNT(*) FROM user_tbl", con);
                RegisteredUsersCount = Convert.ToInt32(cmd.ExecuteScalar());

                // 3. Live products from products_tbl
                cmd = new SqlCommand("SELECT COUNT(*) FROM products_tbl WHERE Status='Approved'", con);
                LiveProductsCount = Convert.ToInt32(cmd.ExecuteScalar());

                // 4. Pending approvals count
                cmd = new SqlCommand("SELECT COUNT(*) FROM products_tbl WHERE Status='Pending'", con);
                PendingApprovalsCount = Convert.ToInt32(cmd.ExecuteScalar());
            }
            catch (Exception)
            {
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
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
            }
            catch (Exception)
            {
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }

        void loadcategories()
        {
            try
            {
                getcon();
                string q = "SELECT Category, COUNT(*) as TotalProducts, SUM(Price) as TotalValue FROM products_tbl GROUP BY Category";
                da = new SqlDataAdapter(q, con);
                ds = new DataSet();
                da.Fill(ds);

                rptCategories.DataSource = ds;
                rptCategories.DataBind();
            }
            catch (Exception)
            {
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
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
                           "FROM user_tbl u " +
                           "LEFT JOIN buyer_tbl b ON u.User_Id = b.User_Id " +
                           "LEFT JOIN seller_tbl s ON u.User_Id = s.User_Id " +
                           "ORDER BY u.User_Id DESC";

                da = new SqlDataAdapter(q, con);
                ds = new DataSet();
                da.Fill(ds);

                rptUsers.DataSource = ds;
                rptUsers.DataBind();
            }
            catch (Exception)
            {
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }

        void loadorders()
        {
            try
            {
                getcon();
                string q = "SELECT o.Order_Id, o.Title, o.Category, o.Price, o.Quantity, (o.Price * o.Quantity) AS TotalPrice, " +
                           "(o.Price * o.Quantity * 0.15) AS Fee, o.OrderDate, o.Status, " +
                           "ISNULL(b.FullName, u.Email) AS BuyerName " +
                           "FROM orders_tbl o " +
                           "INNER JOIN user_tbl u ON o.User_Id = u.User_Id " +
                           "LEFT JOIN buyer_tbl b ON u.User_Id = b.User_Id " +
                           "ORDER BY o.Order_Id DESC";

                da = new SqlDataAdapter(q, con);
                ds = new DataSet();
                da.Fill(ds);

                rptAdminOrders.DataSource = ds;
                rptAdminOrders.DataBind();
            }
            catch (Exception)
            {
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }

        protected void rptModeration_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string prodId = e.CommandArgument.ToString();

            try
            {
                getcon();

                if (e.CommandName == "Approve")
                {
                    cmd = new SqlCommand("UPDATE products_tbl SET Status='Approved' WHERE Product_Id=" + prodId, con);
                    cmd.ExecuteNonQuery();
                    lblAdminMsg.Text = "Product #" + prodId + " approved successfully!";
                    lblAdminMsg.ForeColor = System.Drawing.Color.Green;
                }
                else if (e.CommandName == "Reject")
                {
                    cmd = new SqlCommand("UPDATE products_tbl SET Status='Rejected' WHERE Product_Id=" + prodId, con);
                    cmd.ExecuteNonQuery();
                    lblAdminMsg.Text = "Product #" + prodId + " rejected.";
                    lblAdminMsg.ForeColor = System.Drawing.Color.Red;
                }

                loadmetrics();
                loadmoderationqueue();
            }
            catch (Exception)
            {
                lblAdminMsg.Text = "Unable to update product status.";
                lblAdminMsg.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }

        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteUser")
            {
                string userId = e.CommandArgument.ToString();
                try
                {
                    getcon();
                    // Prevent deleting current logged-in admin
                    if (userId == Session["uid"].ToString())
                    {
                        lblAdminMsg.Text = "Cannot delete the currently logged in administrator!";
                        lblAdminMsg.ForeColor = System.Drawing.Color.Red;
                        return;
                    }

                    cmd = new SqlCommand("DELETE FROM user_tbl WHERE User_Id=" + userId, con);
                    cmd.ExecuteNonQuery();

                    lblAdminMsg.Text = "User account #" + userId + " deleted.";
                    lblAdminMsg.ForeColor = System.Drawing.Color.Green;

                    loadmetrics();
                    loadusers();
                }
                catch (Exception)
                {
                    lblAdminMsg.Text = "Error deleting user account.";
                    lblAdminMsg.ForeColor = System.Drawing.Color.Red;
                }
                finally
                {
                    if (con != null && con.State == ConnectionState.Open) con.Close();
                }
            }
        }
    }
}
