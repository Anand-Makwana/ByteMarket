using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web.UI;

namespace ByteMarket
{
    public partial class CartAction : Page
    {
        SqlConnection con;
        SqlCommand cmd;
        string s = ConfigurationManager.ConnectionStrings["dbstring"].ConnectionString;

        void getcon()
        {
            con = new SqlConnection(s);
            con.Open();
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            Response.ContentType = "application/json";

            if (Session["uid"] == null)
            {
                Response.Write("{\"status\":\"not_logged_in\"}");
                Response.End();
                return;
            }

            string uid = Session["uid"].ToString();
            string action = Request.QueryString["action"] ?? "add";
            string pid = Request.QueryString["pid"];
            string title = Request.QueryString["title"] ?? "Digital Product";
            string category = Request.QueryString["category"] ?? "General";
            string price = Request.QueryString["price"] ?? "19.00";
            string license = Request.QueryString["license"] ?? "Standard License";

            try
            {
                getcon();

                if (action == "add" && !string.IsNullOrEmpty(pid))
                {
                    // Check if already in cart with same license
                    cmd = new SqlCommand("SELECT COUNT(*) FROM cart_tbl WHERE User_Id=" + uid + " AND Product_Id=" + pid + " AND License='" + license.Replace("'", "''") + "'", con);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        cmd = new SqlCommand("UPDATE cart_tbl SET Quantity = Quantity + 1 WHERE User_Id=" + uid + " AND Product_Id=" + pid + " AND License='" + license.Replace("'", "''") + "'", con);
                        cmd.ExecuteNonQuery();
                    }
                    else
                    {
                        cmd = new SqlCommand("INSERT INTO cart_tbl (User_Id, Product_Id, Title, Category, Price, Quantity, License) VALUES (" + uid + ", " + pid + ", '" + title.Replace("'", "''") + "', '" + category.Replace("'", "''") + "', " + price + ", 1, '" + license.Replace("'", "''") + "')", con);
                        cmd.ExecuteNonQuery();
                    }

                    cmd = new SqlCommand("SELECT ISNULL(SUM(Quantity), 0) FROM cart_tbl WHERE User_Id=" + uid, con);
                    int total = Convert.ToInt32(cmd.ExecuteScalar());

                    Response.Write("{\"status\":\"added\", \"total\":" + total + "}");
                }
                else if (action == "remove" && !string.IsNullOrEmpty(pid))
                {
                    cmd = new SqlCommand("DELETE FROM cart_tbl WHERE User_Id=" + uid + " AND Product_Id=" + pid, con);
                    cmd.ExecuteNonQuery();

                    cmd = new SqlCommand("SELECT ISNULL(SUM(Quantity), 0) FROM cart_tbl WHERE User_Id=" + uid, con);
                    int total = Convert.ToInt32(cmd.ExecuteScalar());

                    Response.Write("{\"status\":\"removed\", \"total\":" + total + "}");
                }
                else if (action == "count")
                {
                    cmd = new SqlCommand("SELECT ISNULL(SUM(Quantity), 0) FROM cart_tbl WHERE User_Id=" + uid, con);
                    int total = Convert.ToInt32(cmd.ExecuteScalar());

                    Response.Write("{\"status\":\"count\", \"total\":" + total + "}");
                }
            }
            catch (Exception)
            {
                Response.Write("{\"status\":\"error\"}");
            }
            finally
            {
                if (con != null) con.Close();
            }

            Response.End();
        }
    }
}
