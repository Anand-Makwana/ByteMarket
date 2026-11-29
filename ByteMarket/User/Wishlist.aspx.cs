using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace ByteMarket
{
    public partial class Wishlist : Page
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
                fillwishlist();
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
                         "<defs><linearGradient id='g' x1='0%' y1='0%' x2='100%' y2='100%'><stop offset='0%' stop-color='" + color1 + "' /><stop offset='100%' stop-color='" + color2 + "' /></linearGradient></defs>" +
                         "<rect width='800' height='500' fill='url(#g)' />" +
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

        void fillwishlist()
        {
            try
            {
                getcon();
                string uid = Session["uid"].ToString();

                cmd = new SqlCommand("SELECT * FROM wishlist_tbl WHERE User_Id=" + uid + " ORDER BY Wishlist_Id DESC", con);
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);

                int count = ds.Tables[0].Rows.Count;
                lblWishCount.Text = count.ToString();

                if (count > 0)
                {
                    rptWishlist.DataSource = ds;
                    rptWishlist.DataBind();
                    pnlEmpty.Visible = false;
                    rptWishlist.Visible = true;
                }
                else
                {
                    rptWishlist.Visible = false;
                    pnlEmpty.Visible = true;
                }
            }
            catch (Exception ex)
            {
                lblMsg.Text = "Error loading wishlist.";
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

        protected void rptWishlist_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "RemoveWish")
            {
                try
                {
                    string wishId = e.CommandArgument.ToString();
                    getcon();

                    cmd = new SqlCommand("DELETE FROM wishlist_tbl WHERE Wishlist_Id=" + wishId + " AND User_Id=" + Session["uid"].ToString(), con);
                    cmd.ExecuteNonQuery();

                    lblMsg.Text = "Item removed from wishlist.";
                    lblMsg.ForeColor = System.Drawing.Color.Green;

                    fillwishlist();
                }
                catch (Exception ex)
                {
                    lblMsg.Text = "Unable to remove item.";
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
            else if (e.CommandName == "AddToCart")
            {
                try
                {
                    string pid = e.CommandArgument.ToString();
                    string uid = Session["uid"].ToString();
                    getcon();

                    cmd = new SqlCommand("SELECT Title, Category, Price FROM wishlist_tbl WHERE Product_Id=" + pid + " AND User_Id=" + uid, con);
                    SqlDataReader dr = cmd.ExecuteReader();
                    string title = "Digital Product";
                    string cat = "General";
                    decimal price = 19;
                    if (dr.Read())
                    {
                        title = dr["Title"].ToString();
                        cat = dr["Category"].ToString();
                        price = Convert.ToDecimal(dr["Price"]);
                    }
                    dr.Close();

                    cmd = new SqlCommand("SELECT COUNT(*) FROM cart_tbl WHERE User_Id=" + uid + " AND Product_Id=" + pid, con);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        cmd = new SqlCommand("UPDATE cart_tbl SET Quantity = Quantity + 1 WHERE User_Id=" + uid + " AND Product_Id=" + pid, con);
                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        cmd = new SqlCommand("INSERT INTO cart_tbl (User_Id, Product_Id, Title, Category, Price, Quantity) VALUES (" + uid + ", " + pid + ", '" + title.Replace("'", "''") + "', '" + cat.Replace("'", "''") + "', " + price + ", 1)", con);
                        cmd.ExecuteNonQuery();
                    }

                    Response.Redirect("~/User/Cart.aspx");
                }
                catch (Exception)
                {
                    Response.Redirect("~/User/Cart.aspx");
                }
                finally
                {
                    if (con != null && con.State == ConnectionState.Open) con.Close();
                }
            }
        }
    }
}
