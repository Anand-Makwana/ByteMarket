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
            if (!int.TryParse(Session["uid"].ToString(), out int uid)) return;

            try
            {
                getcon();
                cmd = new SqlCommand("SELECT * FROM wishlist_tbl WHERE User_Id = @Uid ORDER BY Wishlist_Id DESC", con);
                cmd.Parameters.AddWithValue("@Uid", uid);
                da = new SqlDataAdapter(cmd);
                ds = new DataSet();
                da.Fill(ds);
                con.Close();

                int count = ds.Tables[0].Rows.Count;
                lblWishCount.Text = count.ToString();

                rptWishlist.DataSource = ds;
                rptWishlist.DataBind();
                rptWishlist.Visible = count > 0;
                pnlEmpty.Visible = count == 0;
            }
            catch
            {
                lblMsg.Text = "Error loading wishlist.";
                lblMsg.ForeColor = System.Drawing.Color.Red;
            }
        }

        protected void rptWishlist_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (!int.TryParse(Session["uid"].ToString(), out int uid)) return;

            if (e.CommandName == "RemoveWish")
            {
                if (!int.TryParse(e.CommandArgument.ToString(), out int wishId)) return;

                try
                {
                    getcon();
                    cmd = new SqlCommand("DELETE FROM wishlist_tbl WHERE Wishlist_Id = @Wid AND User_Id = @Uid", con);
                    cmd.Parameters.AddWithValue("@Wid", wishId);
                    cmd.Parameters.AddWithValue("@Uid", uid);
                    cmd.ExecuteNonQuery();
                    con.Close();

                    lblMsg.Text = "Item removed from wishlist.";
                    lblMsg.ForeColor = System.Drawing.Color.Green;
                    fillwishlist();
                }
                catch
                {
                    lblMsg.Text = "Unable to remove item.";
                    lblMsg.ForeColor = System.Drawing.Color.Red;
                }
            }
            else if (e.CommandName == "AddToCart")
            {
                if (!int.TryParse(e.CommandArgument.ToString(), out int pid)) return;

                try
                {
                    getcon();

                    string title = "Digital Product";
                    string cat = "General";
                    decimal price = 19m;

                    cmd = new SqlCommand("SELECT TOP 1 Title, Category, Price FROM wishlist_tbl WHERE Product_Id = @Pid AND User_Id = @Uid", con);
                    cmd.Parameters.AddWithValue("@Pid", pid);
                    cmd.Parameters.AddWithValue("@Uid", uid);
                    SqlDataReader dr = cmd.ExecuteReader();
                    if (dr.Read())
                    {
                        title = dr["Title"].ToString();
                        cat = dr["Category"].ToString();
                        price = Convert.ToDecimal(dr["Price"]);
                    }
                    dr.Close();

                    string upsertSql = "IF EXISTS (SELECT 1 FROM cart_tbl WHERE User_Id = @Uid AND Product_Id = @Pid AND License = 'Standard License') " +
                                       "UPDATE cart_tbl SET Quantity = Quantity + 1 WHERE User_Id = @Uid AND Product_Id = @Pid AND License = 'Standard License' " +
                                       "ELSE INSERT INTO cart_tbl (User_Id, Product_Id, Title, Category, Price, Quantity, License) VALUES (@Uid, @Pid, @Title, @Cat, @Price, 1, 'Standard License')";
                    cmd = new SqlCommand(upsertSql, con);
                    cmd.Parameters.AddWithValue("@Uid", uid);
                    cmd.Parameters.AddWithValue("@Pid", pid);
                    cmd.Parameters.AddWithValue("@Title", title);
                    cmd.Parameters.AddWithValue("@Cat", cat);
                    cmd.Parameters.AddWithValue("@Price", price);
                    cmd.ExecuteNonQuery();
                    con.Close();

                    Response.Redirect("~/User/Cart.aspx");
                }
                catch
                {
                    Response.Redirect("~/User/Cart.aspx");
                }
            }
        }
    }
}
