using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace ByteMarket
{
    public partial class Checkout : Page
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
            if (Session["uid"] == null)
            {
                Response.Redirect("~/Login.aspx");
                return;
            }

            if (!IsPostBack)
            {
                loadcheckoutdetails();
            }
        }

        void loadcheckoutdetails()
        {
            try
            {
                getcon();
                string uid = Session["uid"].ToString();

                // 1. Load Buyer Billing Info
                string qUser = "SELECT u.Email, b.FullName, b.Mobile, b.City " +
                               "FROM user_tbl u " +
                               "LEFT JOIN buyer_tbl b ON u.User_Id = b.User_Id " +
                               "WHERE u.User_Id = " + uid;

                cmd = new SqlCommand(qUser, con);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtBillingEmail.Text = dr["Email"].ToString();
                    txtBillingName.Text = dr["FullName"] != DBNull.Value ? dr["FullName"].ToString() : "";
                    txtBillingPhone.Text = dr["Mobile"] != DBNull.Value ? dr["Mobile"].ToString() : "";
                    txtBillingCity.Text = dr["City"] != DBNull.Value ? dr["City"].ToString() : "";
                }
                dr.Close();

                // Check if this is a Direct "Buy Now" for a single product
                string buyNow = Request.QueryString["buyNow"];
                if (buyNow == "1" && !string.IsNullOrEmpty(Request.QueryString["pid"]))
                {
                    DataTable dt = new DataTable();
                    dt.Columns.Add("Product_Id", typeof(int));
                    dt.Columns.Add("Title", typeof(string));
                    dt.Columns.Add("Category", typeof(string));
                    dt.Columns.Add("Price", typeof(decimal));
                    dt.Columns.Add("Quantity", typeof(int));
                    dt.Columns.Add("License", typeof(string));

                    int pid = Convert.ToInt32(Request.QueryString["pid"]);
                    string title = Request.QueryString["title"] ?? "Digital Product";
                    string cat = Request.QueryString["category"] ?? "General";
                    decimal price = Convert.ToDecimal(Request.QueryString["price"] ?? "19.00");
                    string license = Request.QueryString["license"] ?? "Standard License";

                    dt.Rows.Add(pid, title, cat, price, 1, license);

                    rptCheckoutItems.DataSource = dt;
                    rptCheckoutItems.DataBind();

                    lblSubtotal.Text = price.ToString("N2");
                    lblTotal.Text = price.ToString("N2");
                    return;
                }

                // 2. Otherwise load all Cart Items for full cart Checkout
                da = new SqlDataAdapter("SELECT * FROM cart_tbl WHERE User_Id=" + uid, con);
                ds = new DataSet();
                da.Fill(ds);

                if (ds.Tables[0].Rows.Count > 0)
                {
                    rptCheckoutItems.DataSource = ds;
                    rptCheckoutItems.DataBind();

                    decimal total = 0;
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        decimal price = Convert.ToDecimal(row["Price"]);
                        int qty = Convert.ToInt32(row["Quantity"]);
                        total += (price * qty);
                    }

                    lblSubtotal.Text = total.ToString("N2");
                    lblTotal.Text = total.ToString("N2");
                }
                else
                {
                    Response.Redirect("~/User/Cart.aspx");
                }
            }
            catch (Exception)
            {
                lblCheckoutMsg.Text = "Error loading checkout details.";
                lblCheckoutMsg.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }

        protected void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            try
            {
                getcon();
                string uid = Session["uid"].ToString();
                string buyNow = Request.QueryString["buyNow"];

                if (buyNow == "1" && !string.IsNullOrEmpty(Request.QueryString["pid"]))
                {
                    // Order only this single "Buy Now" item
                    int pid = Convert.ToInt32(Request.QueryString["pid"]);
                    string title = Request.QueryString["title"] ?? "Digital Product";
                    string cat = Request.QueryString["category"] ?? "General";
                    decimal price = Convert.ToDecimal(Request.QueryString["price"] ?? "19.00");
                    string license = Request.QueryString["license"] ?? "Standard License";

                    string insertSingle = "INSERT INTO orders_tbl (User_Id, Product_Id, Title, Category, Price, Quantity, OrderDate, Status, License) " +
                                          "VALUES (" + uid + ", " + pid + ", '" + title.Replace("'", "''") + "', '" + cat.Replace("'", "''") + "', " + price + ", 1, GETDATE(), 'Completed', '" + license.Replace("'", "''") + "')";

                    cmd = new SqlCommand(insertSingle, con);
                    cmd.ExecuteNonQuery();

                    Response.Write("<script>alert('Payment Successful via UPI! Your single item order has been placed.'); window.location='BuyerDashboard.aspx?tab=orders';</script>");
                    return;
                }

                // Normal Cart Checkout: Copy all cart items into orders_tbl
                string insertOrders = "INSERT INTO orders_tbl (User_Id, Product_Id, Title, Category, Price, Quantity, OrderDate, Status, License) " +
                                      "SELECT User_Id, Product_Id, Title, Category, Price, Quantity, GETDATE(), 'Completed', License " +
                                      "FROM cart_tbl WHERE User_Id=" + uid;

                cmd = new SqlCommand(insertOrders, con);
                cmd.ExecuteNonQuery();

                // Clear cart
                cmd = new SqlCommand("DELETE FROM cart_tbl WHERE User_Id=" + uid, con);
                cmd.ExecuteNonQuery();

                Response.Write("<script>alert('Payment Successful! Order placed successfully.'); window.location='BuyerDashboard.aspx?tab=orders';</script>");
            }
            catch (Exception)
            {
                lblCheckoutMsg.Text = "Order processing failed. Please try again.";
                lblCheckoutMsg.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open) con.Close();
            }
        }
    }
}
