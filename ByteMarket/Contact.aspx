<%@ Page Title="Contact Us" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Contact.aspx.cs" Inherits="ByteMarket.Contact" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="background-color: var(--bg-subtle); border-bottom: 1px solid var(--border-color); padding: 48px 0; text-align: center;">
        <div class="container">
            <span class="badge badge-teal" style="margin-bottom: 12px; font-size: 0.85rem;">Help & Support</span>
            <h1 style="font-size: 2.5rem; margin-bottom: 12px; font-weight: 800;">Get In Touch</h1>
            <p style="color: var(--text-muted); max-width: 600px; margin: 0 auto; font-size: 1.05rem; line-height: 1.6;">
                Have questions about a product, licensing, or need assistance? Send us a message and our support team will get back to you.
            </p>
        </div>
    </div>

    <div class="container section-py">
        <div style="max-width: 650px; margin: 0 auto; background: var(--bg-surface); border: 1px solid var(--border-color); border-radius: var(--radius-xl); padding: 36px; box-shadow: var(--shadow-sm);">
            
            <div class="form-group" style="margin-bottom: 20px;">
                <label class="form-label">Your Name</label>
                <asp:TextBox ID="txtName" runat="server" CssClass="form-control" placeholder="Enter your full name"></asp:TextBox>
            </div>

            <div class="form-group" style="margin-bottom: 20px;">
                <label class="form-label">Email Address</label>
                <asp:TextBox ID="txtEmail" runat="server" CssClass="form-control" placeholder="name@example.com"></asp:TextBox>
            </div>

            <div class="form-group" style="margin-bottom: 20px;">
                <label class="form-label">Subject</label>
                <asp:TextBox ID="txtSubject" runat="server" CssClass="form-control" placeholder="Order inquiry, licensing, feedback..."></asp:TextBox>
            </div>

            <div class="form-group" style="margin-bottom: 24px;">
                <label class="form-label">Message</label>
                <asp:TextBox ID="txtMessage" runat="server" TextMode="MultiLine" Rows="5" CssClass="form-control" placeholder="Write your message here..."></asp:TextBox>
            </div>

            <asp:Button ID="btnSendMessage" runat="server" Text="Send Message" CssClass="btn btn-primary" Width="100%" OnClick="btnSendMessage_Click" />

            <div style="margin-top: 24px; padding-top: 20px; border-top: 1px solid var(--border-color); display: flex; justify-content: space-around; text-align: center;">
                <div>
                    <div style="font-size: 0.82rem; color: var(--text-muted);">Email Support</div>
                    <div style="font-weight: 600; font-size: 0.95rem;">support@bytemarket.io</div>
                </div>
                <div>
                    <div style="font-size: 0.82rem; color: var(--text-muted);">Response Time</div>
                    <div style="font-weight: 600; font-size: 0.95rem;">Within 24 Hours</div>
                </div>
            </div>
        </div>
    </div>
</asp:Content>
