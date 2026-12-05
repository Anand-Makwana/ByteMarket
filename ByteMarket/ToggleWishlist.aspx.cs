using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Web;
using System.Web.Script.Serialization;
using System.Web.UI;

namespace ByteMarket
{
    public partial class ToggleWishlist : Page
    {
        string s = ConfigurationManager.ConnectionStrings["dbstring"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["uid"] == null || !int.TryParse(Session["uid"].ToString(), out int uid))
            {
                SendJson(new { status = "not_logged_in", ids = new int[0] });
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(s))
                {
                    con.Open();

                    if (int.TryParse(Request.QueryString["pid"], out int pid))
                    {
                        string title = Request.QueryString["title"] ?? "Digital Product";
                        string category = Request.QueryString["category"] ?? "General";
                        if (!decimal.TryParse(Request.QueryString["price"], out decimal price) || price <= 0)
                            price = 19.00m;

                        int exists;
                        using (SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM wishlist_tbl WHERE User_Id = @Uid AND Product_Id = @Pid", con))
                        {
                            checkCmd.Parameters.AddWithValue("@Uid", uid);
                            checkCmd.Parameters.AddWithValue("@Pid", pid);
                            exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                        }

                        string status;
                        if (exists > 0)
                        {
                            using (SqlCommand delCmd = new SqlCommand("DELETE FROM wishlist_tbl WHERE User_Id = @Uid AND Product_Id = @Pid", con))
                            {
                                delCmd.Parameters.AddWithValue("@Uid", uid);
                                delCmd.Parameters.AddWithValue("@Pid", pid);
                                delCmd.ExecuteNonQuery();
                            }
                            status = "removed";
                        }
                        else
                        {
                            using (SqlCommand insCmd = new SqlCommand("INSERT INTO wishlist_tbl (User_Id, Product_Id, Title, Category, Price) VALUES (@Uid, @Pid, @Title, @Cat, @Price)", con))
                            {
                                insCmd.Parameters.AddWithValue("@Uid", uid);
                                insCmd.Parameters.AddWithValue("@Pid", pid);
                                insCmd.Parameters.AddWithValue("@Title", title);
                                insCmd.Parameters.AddWithValue("@Cat", category);
                                insCmd.Parameters.AddWithValue("@Price", price);
                                insCmd.ExecuteNonQuery();
                            }
                            status = "added";
                        }

                        int total;
                        using (SqlCommand countCmd = new SqlCommand("SELECT COUNT(*) FROM wishlist_tbl WHERE User_Id = @Uid", con))
                        {
                            countCmd.Parameters.AddWithValue("@Uid", uid);
                            total = Convert.ToInt32(countCmd.ExecuteScalar());
                        }

                        SendJson(new { status, total });
                    }
                    else
                    {
                        List<int> ids = new List<int>();
                        using (SqlCommand listCmd = new SqlCommand("SELECT Product_Id FROM wishlist_tbl WHERE User_Id = @Uid", con))
                        {
                            listCmd.Parameters.AddWithValue("@Uid", uid);
                            using (SqlDataReader dr = listCmd.ExecuteReader())
                            {
                                while (dr.Read())
                                    ids.Add(Convert.ToInt32(dr["Product_Id"]));
                            }
                        }

                        SendJson(new { status = "success", total = ids.Count, ids });
                    }
                }
            }
            catch
            {
                SendJson(new { status = "error", ids = new int[0] });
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
