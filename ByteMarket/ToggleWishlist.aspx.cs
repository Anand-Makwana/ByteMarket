using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;

namespace ByteMarket
{
    public partial class ToggleWishlist : Page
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
            Response.ContentType = "application/json";

            if (Session["uid"] == null)
            {
                Response.Write("{\"status\":\"not_logged_in\",\"ids\":[]}");
                Response.End();
                return;
            }

            string uid = Session["uid"].ToString();
            string pid = Request.QueryString["pid"];
            string title = Request.QueryString["title"] ?? "Digital Product";
            string category = Request.QueryString["category"] ?? "General";
            string price = Request.QueryString["price"] ?? "19.00";

            if (!string.IsNullOrEmpty(pid))
            {
                try
                {
                    getcon();

                    cmd = new SqlCommand("SELECT COUNT(*) FROM wishlist_tbl WHERE User_Id=" + uid + " AND Product_Id=" + pid, con);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        cmd = new SqlCommand("DELETE FROM wishlist_tbl WHERE User_Id=" + uid + " AND Product_Id=" + pid, con);
                        cmd.ExecuteNonQuery();

                        cmd = new SqlCommand("SELECT COUNT(*) FROM wishlist_tbl WHERE User_Id=" + uid, con);
                        int total = Convert.ToInt32(cmd.ExecuteScalar());

                        Response.Write("{\"status\":\"removed\", \"total\":" + total + "}");
                    }
                    else
                    {
                        cmd = new SqlCommand("INSERT INTO wishlist_tbl (User_Id, Product_Id, Title, Category, Price) VALUES (" + uid + ", " + pid + ", '" + title.Replace("'", "''") + "', '" + category.Replace("'", "''") + "', " + price + ")", con);
                        cmd.ExecuteNonQuery();

                        cmd = new SqlCommand("SELECT COUNT(*) FROM wishlist_tbl WHERE User_Id=" + uid, con);
                        int total = Convert.ToInt32(cmd.ExecuteScalar());

                        Response.Write("{\"status\":\"added\", \"total\":" + total + "}");
                    }
                }
                catch (Exception ex)
                {
                    Response.Write("{\"status\":\"error\"}");
                }
                finally
                {
                    if (con != null) con.Close();
                }
            }
            else
            {
                // Return total count and list of active product IDs for this user
                try
                {
                    getcon();
                    cmd = new SqlCommand("SELECT Product_Id FROM wishlist_tbl WHERE User_Id=" + uid, con);
                    da = new SqlDataAdapter(cmd);
                    ds = new DataSet();
                    da.Fill(ds);

                    System.Text.StringBuilder sb = new System.Text.StringBuilder();
                    sb.Append("[");
                    for (int i = 0; i < ds.Tables[0].Rows.Count; i++)
                    {
                        if (i > 0) sb.Append(",");
                        sb.Append(ds.Tables[0].Rows[i]["Product_Id"].ToString());
                    }
                    sb.Append("]");

                    int total = ds.Tables[0].Rows.Count;
                    Response.Write("{\"status\":\"success\", \"total\":" + total + ", \"ids\":" + sb.ToString() + "}");
                }
                catch (Exception)
                {
                    Response.Write("{\"status\":\"error\", \"ids\":[]}");
                }
                finally
                {
                    if (con != null) con.Close();
                }
            }

            Response.End();
        }
    }
}
