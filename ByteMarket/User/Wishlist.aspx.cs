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
                Response.Redirect("~/User/Cart.aspx");
            }
        }
    }
}
