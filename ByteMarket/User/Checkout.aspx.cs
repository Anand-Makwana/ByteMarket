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
                loadcheckoutdetails();
            }
        }

        void loadcheckoutdetails()
        {
            if (!int.TryParse(Session["uid"].ToString(), out int uid)) return;

            try
            {
                getcon();
                DatabaseSetup.EnsureFeatureTables(con);

                cmd = new SqlCommand("SELECT u.Email, b.FullName, b.Mobile, b.City FROM user_tbl u LEFT JOIN buyer_tbl b ON u.User_Id = b.User_Id WHERE u.User_Id = @Uid", con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                SqlDataReader dr = cmd.ExecuteReader();
                if (dr.Read())
                {
                    txtBillingEmail.Text = dr["Email"].ToString();
                    txtBillingName.Text = dr["FullName"] != DBNull.Value ? dr["FullName"].ToString() : "";
                    txtBillingPhone.Text = dr["Mobile"] != DBNull.Value ? dr["Mobile"].ToString() : "";
                    txtBillingCity.Text = dr["City"] != DBNull.Value ? dr["City"].ToString() : "";
                }
                dr.Close();

                if (Request.QueryString["buyNow"] == "1" && int.TryParse(Request.QueryString["pid"], out int pid))
                {
                    string title = Request.QueryString["title"] ?? "Digital Product";
                    string cat = Request.QueryString["category"] ?? "General";
                    string license = Request.QueryString["license"] ?? "Standard License";
                    decimal price = 19.00m;
                    decimal.TryParse(Request.QueryString["price"], out price);
                    if (price <= 0) price = 19.00m;

                    DataTable dtSingle = new DataTable();
                    dtSingle.Columns.Add("Product_Id", typeof(int));
                    dtSingle.Columns.Add("Title", typeof(string));
                    dtSingle.Columns.Add("Category", typeof(string));
                    dtSingle.Columns.Add("Price", typeof(decimal));
                    dtSingle.Columns.Add("Quantity", typeof(int));
                    dtSingle.Columns.Add("License", typeof(string));
                    dtSingle.Rows.Add(pid, title, cat, price, 1, license);

                    con.Close();
                    rptCheckoutItems.DataSource = dtSingle;
                    rptCheckoutItems.DataBind();
                    UpdateTotals(price);
                    return;
                }

                cmd = new SqlCommand("SELECT * FROM cart_tbl WHERE User_Id = @Uid", con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                con.Close();

                if (ds.Tables[0].Rows.Count == 0)
                {
                    Response.Redirect("~/User/Cart.aspx");
                    return;
                }

                rptCheckoutItems.DataSource = ds;
                rptCheckoutItems.DataBind();

                decimal total = 0;
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    total += Convert.ToDecimal(row["Price"]) * Convert.ToInt32(row["Quantity"]);
                }

                UpdateTotals(total);
            }
            catch
            {
                lblCheckoutMsg.Text = "Error loading checkout details.";
                lblCheckoutMsg.ForeColor = System.Drawing.Color.Red;
            }
        }

        void UpdateTotals(decimal subtotal)
        {
            ViewState["Subtotal"] = subtotal;
            int discountPercent = ViewState["DiscountPercent"] != null ? Convert.ToInt32(ViewState["DiscountPercent"]) : 0;
            decimal discountAmount = Math.Round(subtotal * discountPercent / 100m, 2);
            decimal finalTotal = Math.Max(0, subtotal - discountAmount);

            lblSubtotal.Text = subtotal.ToString("N2");
            lblDiscount.Text = discountAmount.ToString("N2");
            lblTotal.Text = finalTotal.ToString("N2");
        }

        protected void btnApplyPromo_Click(object sender, EventArgs e)
        {
            string code = txtPromoCode.Text.Trim().ToUpper();
            decimal subtotal = ViewState["Subtotal"] != null ? Convert.ToDecimal(ViewState["Subtotal"]) : 0m;

            if (string.IsNullOrEmpty(code))
            {
                ViewState["DiscountPercent"] = 0;
                lblPromoMsg.Text = "Please enter a promo code.";
                lblPromoMsg.ForeColor = System.Drawing.Color.Red;
                UpdateTotals(subtotal);
                return;
            }

            try
            {
                getcon();
                DatabaseSetup.EnsureFeatureTables(con);

                cmd = new SqlCommand("SELECT DiscountPercent FROM coupons_tbl WHERE Code = @Code AND IsActive = 1 AND (ExpiryDate IS NULL OR ExpiryDate >= CAST(GETDATE() AS DATE))", con);
                cmd.Parameters.AddWithValue("@Code", code);
                object result = cmd.ExecuteScalar();
                con.Close();

                if (result == null)
                {
                    ViewState["DiscountPercent"] = 0;
                    lblPromoMsg.Text = "Invalid or expired promo code.";
                    lblPromoMsg.ForeColor = System.Drawing.Color.Red;
                }
                else
                {
                    int percent = Convert.ToInt32(result);
                    ViewState["DiscountPercent"] = percent;
                    lblPromoMsg.Text = "Promo \"" + code + "\" applied (" + percent + "% OFF)!";
                    lblPromoMsg.ForeColor = System.Drawing.Color.Green;
                }
            }
            catch
            {
                lblPromoMsg.Text = "Unable to validate promo code.";
                lblPromoMsg.ForeColor = System.Drawing.Color.Red;
            }

            UpdateTotals(subtotal);
        }

        protected void btnConfirmOrder_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(Session["uid"].ToString(), out int uid)) return;

            int discountPercent = ViewState["DiscountPercent"] != null ? Convert.ToInt32(ViewState["DiscountPercent"]) : 0;
            decimal priceFactor = (100m - discountPercent) / 100m;

            try
            {
                getcon();

                if (Request.QueryString["buyNow"] == "1" && int.TryParse(Request.QueryString["pid"], out int pid))
                {
                    string title = Request.QueryString["title"] ?? "Digital Product";
                    string cat = Request.QueryString["category"] ?? "General";
                    string license = Request.QueryString["license"] ?? "Standard License";
                    if (!decimal.TryParse(Request.QueryString["price"], out decimal price) || price <= 0)
                        price = 19.00m;

                    decimal finalPrice = Math.Round(price * priceFactor, 2);

                    cmd = new SqlCommand("INSERT INTO orders_tbl (User_Id, Product_Id, Title, Category, Price, Quantity, OrderDate, Status, License) VALUES (@Uid, @Pid, @Title, @Category, @Price, 1, GETDATE(), 'Completed', @License)", con);
                    cmd.Parameters.AddWithValue("@Uid", uid);
                    cmd.Parameters.AddWithValue("@Pid", pid);
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@Category", cat);
                    cmd.Parameters.AddWithValue("@Price", finalPrice);
                    cmd.Parameters.AddWithValue("@License", license);
                    cmd.ExecuteNonQuery();
                    con.Close();

                    ClientScript.RegisterStartupScript(GetType(), "buyNowOk", "alert('Payment Successful! Your order has been placed.'); window.location='BuyerDashboard.aspx?tab=orders';", true);
                    return;
                }

                cmd = new SqlCommand("INSERT INTO orders_tbl (User_Id, Product_Id, Title, Category, Price, Quantity, OrderDate, Status, License) SELECT User_Id, Product_Id, Title, Category, ROUND(Price * @Factor, 2), Quantity, GETDATE(), 'Completed', License FROM cart_tbl WHERE User_Id = @Uid", con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                cmd.Parameters.AddWithValue("@Factor", priceFactor);
                int insertedRows = cmd.ExecuteNonQuery();

                if (insertedRows == 0)
                {
                    con.Close();
                    Response.Redirect("~/User/Cart.aspx");
                    return;
                }

                cmd = new SqlCommand("DELETE FROM cart_tbl WHERE User_Id = @Uid", con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                cmd.ExecuteNonQuery();
                con.Close();

                ClientScript.RegisterStartupScript(GetType(), "cartOrderOk", "alert('Payment Successful! Order placed successfully.'); window.location='BuyerDashboard.aspx?tab=orders';", true);
            }
            catch
            {
                lblCheckoutMsg.Text = "Order processing failed. Please try again.";
                lblCheckoutMsg.ForeColor = System.Drawing.Color.Red;
            }
        }
    }
}
