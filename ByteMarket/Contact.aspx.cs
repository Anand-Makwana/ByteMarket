using System;
using System.Web.UI;

namespace ByteMarket
{
    public partial class Contact : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSendMessage_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txtName.Text) && !string.IsNullOrEmpty(txtEmail.Text) && !string.IsNullOrEmpty(txtMessage.Text))
            {
                Response.Write("<script>alert('Thank you! Your message has been sent successfully. We will reply soon.');</script>");
                txtName.Text = "";
                txtEmail.Text = "";
                txtSubject.Text = "";
                txtMessage.Text = "";
            }
            else
            {
                Response.Write("<script>alert('Please fill out Name, Email, and Message.');</script>");
            }
        }
    }
}
