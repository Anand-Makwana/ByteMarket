using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ByteMarket
{
    public partial class Cart : Page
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
                fillcart();
            }
        }

        public string GetProductImage(object pidObj)
        {
            int pid = 1;
            int.TryParse(pidObj != null ? pidObj.ToString() : "1", out pid);

            string title = "Product";
            string cat = "Category";
            string color1 = "#6366f1";
            string color2 = "#4338ca";

            switch (pid)
            {
                case 1:
                    title = "Nova Admin"; cat = "UI KIT"; color1 = "#6366f1"; color2 = "#4338ca"; break;
                case 2:
                    title = "SaaS Launchpad"; cat = "STARTUP"; color1 = "#0d9488"; color2 = "#0f766e"; break;
                case 3:
                    title = "PixelGlyph"; cat = "ICONS"; color1 = "#7c3aed"; color2 = "#5b21b6"; break;
                case 4:
                    title = "DevForge"; cat = "TEMPLATE"; color1 = "#059669"; color2 = "#047857"; break;
                case 5:
                    title = "ShopSphere"; cat = "THEME"; color1 = "#2563eb"; color2 = "#1d4ed8"; break;
                case 6:
                    title = "Aura 3D"; cat = "3D ASSETS"; color1 = "#db2777"; color2 = "#be185d"; break;
                case 7:
                    title = "FinFlow"; cat = "FINTECH"; color1 = "#0284c7"; color2 = "#0369a1"; break;
                case 8:
                    title = "MonoFont"; cat = "FONT"; color1 = "#d97706"; color2 = "#b45309"; break;
                default:
                    title = "ByteMarket"; cat = "ASSETS"; color1 = "#4f46e5"; color2 = "#06b6d4"; break;
            }

            string svg = "<svg xmlns='http://www.w3.org/2000/svg' viewBox='0 0 800 500' width='100%' height='100%'>" +
                         "<defs><linearGradient id='gc' x1='0%' y1='0%' x2='100%' y2='100%'><stop offset='0%' stop-color='" + color1 + "' /><stop offset='100%' stop-color='" + color2 + "' /></linearGradient></defs>" +
                         "<rect width='800' height='500' fill='url(#gc)' />" +
                         "<g transform='translate(100, 60)'>" +
                         "<rect width='600' height='380' rx='16' fill='#ffffff' fill-opacity='0.95' />" +
                         "<circle cx='30' cy='28' r='6' fill='#ef4444' /><circle cx='50' cy='28' r='6' fill='#f59e0b' /><circle cx='70' cy='28' r='6' fill='#10b981' />" +
                         "<rect x='100' y='20' width='220' height='16' rx='8' fill='#e2e8f0' />" +
                         "<rect x='30' y='60' width='160' height='280' rx='10' fill='#f8fafc' />" +
                         "<rect x='210' y='60' width='360' height='140' rx='10' fill='" + color1 + "' fill-opacity='0.15' />" +
                         "<text x='390' y='140' font-family='sans-serif' font-weight='900' font-size='28' fill='" + color1 + "' text-anchor='middle'>" + cat + "</text>" +
                         "<text x='390' y='290' font-family='sans-serif' font-weight='700' font-size='20' fill='#0f172a' text-anchor='middle'>" + title + "</text>" +
                         "</g></svg>";

            return "data:image/svg+xml;utf8," + Uri.EscapeDataString(svg);
        }

        void fillcart()
        {
            try
            {
                getcon();
                string uid = Session["uid"].ToString();

                cmd = new SqlCommand("SELECT * FROM cart_tbl WHERE User_Id=" + uid + " ORDER BY Cart_Id DESC", con);
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);

                int count = ds.Tables[0].Rows.Count;

                if (count > 0)
                {
                    rptCart.DataSource = ds;
                    rptCart.DataBind();

                    decimal total = 0;
                    foreach (DataRow row in ds.Tables[0].Rows)
                    {
                        decimal price = Convert.ToDecimal(row["Price"]);
                        int qty = Convert.ToInt32(row["Quantity"]);
                        total += (price * qty);
                    }

                    lblSubtotal.Text = total.ToString("N2");
                    lblTotal.Text = total.ToString("N2");

                    pnlCart.Visible = true;
                    pnlEmptyCart.Visible = false;
                }
                else
                {
                    pnlCart.Visible = false;
                    pnlEmptyCart.Visible = true;
                }
            }
            catch (Exception)
            {
                lblMsg.Text = "Error loading cart.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        protected void rptCart_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            string cartId = e.CommandArgument.ToString();
            string uid = Session["uid"].ToString();

            try
            {
                getcon();

                if (e.CommandName == "RemoveItem")
                {
                    cmd = new SqlCommand("DELETE FROM cart_tbl WHERE Cart_Id=" + cartId + " AND User_Id=" + uid, con);
                    cmd.ExecuteNonQuery();

                    lblMsg.Text = "Item removed from cart.";
                    lblMsg.ForeColor = System.Drawing.Color.Green;
                }
                else if (e.CommandName == "IncreaseQty")
                {
                    cmd = new SqlCommand("UPDATE cart_tbl SET Quantity = Quantity + 1 WHERE Cart_Id=" + cartId + " AND User_Id=" + uid, con);
                    cmd.ExecuteNonQuery();
                }
                else if (e.CommandName == "DecreaseQty")
                {
                    cmd = new SqlCommand("SELECT Quantity FROM cart_tbl WHERE Cart_Id=" + cartId + " AND User_Id=" + uid, con);
                    int currentQty = Convert.ToInt32(cmd.ExecuteScalar());

                    if (currentQty > 1)
                    {
                        cmd = new SqlCommand("UPDATE cart_tbl SET Quantity = Quantity - 1 WHERE Cart_Id=" + cartId + " AND User_Id=" + uid, con);
                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        cmd = new SqlCommand("DELETE FROM cart_tbl WHERE Cart_Id=" + cartId + " AND User_Id=" + uid, con);
                        cmd.ExecuteNonQuery();
                    }
                }

                fillcart();
            }
            catch (Exception)
            {
                lblMsg.Text = "Unable to update cart.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
            }
            finally
            {
                if (con != null && con.State == ConnectionState.Open)
                {
                    con.Close();
                }
            }
        }

        protected void btnCheckout_Click(object sender, EventArgs e)
        {
            Response.Write("<script>alert('Order placed successfully! Thank you for your purchase.'); window.location='BuyerDashboard.aspx';</script>");
        }
    }
}
