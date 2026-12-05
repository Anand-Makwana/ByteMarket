using System;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;

namespace ByteMarket
{
    public partial class CartAction : Page
    {
        string s = ConfigurationManager.ConnectionStrings["dbstring"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["uid"] == null || !int.TryParse(Session["uid"].ToString(), out int uid))
            {
                SendJson(new { status = "not_logged_in" });
                return;
            }

            string action = Request.QueryString["action"] ?? "add";
            string title = Request.QueryString["title"] ?? "Digital Product";
            string category = Request.QueryString["category"] ?? "General";
            string license = Request.QueryString["license"] ?? "Standard License";

            if (!decimal.TryParse(Request.QueryString["price"], out decimal price) || price <= 0)
                price = 19.00m;

            try
            {
                using (SqlConnection con = new SqlConnection(s))
                {
                    con.Open();

                    if (action == "add" && int.TryParse(Request.QueryString["pid"], out int addPid))
                    {
                        string upsertSql = @"IF EXISTS (SELECT 1 FROM cart_tbl WHERE User_Id = @Uid AND Product_Id = @Pid AND License = @License)
                                                 UPDATE cart_tbl SET Quantity = Quantity + 1 WHERE User_Id = @Uid AND Product_Id = @Pid AND License = @License
                                             ELSE
                                                 INSERT INTO cart_tbl (User_Id, Product_Id, Title, Category, Price, Quantity, License)
                                                 VALUES (@Uid, @Pid, @Title, @Cat, @Price, 1, @License)";

                        using (SqlCommand cmd = new SqlCommand(upsertSql, con))
                        {
                            cmd.Parameters.AddWithValue("@Uid", uid);
                            cmd.Parameters.AddWithValue("@Pid", addPid);
                            cmd.Parameters.AddWithValue("@Title", title);
                            cmd.Parameters.AddWithValue("@Cat", category);
                            cmd.Parameters.AddWithValue("@Price", price);
                            cmd.Parameters.AddWithValue("@License", license);
                            cmd.ExecuteNonQuery();
                        }

                        SendJson(new { status = "added", total = GetCartTotal(con, uid) });
                    }
                    else if (action == "remove" && int.TryParse(Request.QueryString["pid"], out int remPid))
                    {
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM cart_tbl WHERE User_Id = @Uid AND Product_Id = @Pid", con))
                        {
                            cmd.Parameters.AddWithValue("@Uid", uid);
                            cmd.Parameters.AddWithValue("@Pid", remPid);
                            cmd.ExecuteNonQuery();
                        }

                        SendJson(new { status = "removed", total = GetCartTotal(con, uid) });
                    }
                    else if (action == "count")
                    {
                        SendJson(new { status = "count", total = GetCartTotal(con, uid) });
                    }
                    else
                    {
                        SendJson(new { status = "error" });
                    }
                }
            }
            catch
            {
                SendJson(new { status = "error" });
            }
        }

        int GetCartTotal(SqlConnection con, int uid)
        {
            using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(SUM(Quantity), 0) FROM cart_tbl WHERE User_Id = @Uid", con))
            {
                cmd.Parameters.AddWithValue("@Uid", uid);
                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        void SendJson(object payload)
        {
            Response.Clear();
            Response.ContentType = "application/json";
            Response.Write(new JavaScriptSerializer().Serialize(payload));
            Response.Flush();
            Response.SuppressContent = true;
            HttpContext.Current.ApplicationInstance.CompleteRequest();
        }
    }
}
