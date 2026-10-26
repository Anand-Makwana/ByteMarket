<%@ Page Title="Create Account" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Register.aspx.cs" Inherits="ByteMarket.Register" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb & Header -->
    <div style="background-color: var(--bg-subtle); border-bottom: 1px solid var(--border-color); padding: 28px 0;">
        <div class="container" style="text-align: center;">
            <h1 style="font-size: 2.2rem; margin-bottom: 6px;">Create Your Account</h1>
            <p style="color: var(--text-muted); font-size: 1rem; margin-bottom: 0;">
                Join ByteMarket as a Buyer or Seller today.
            </p>
        </div>
    </div>

    <div class="container section-py-sm">
        <div class="auth-wrapper">
            <!-- Form: Create Account -->
            <div id="registerFormPanel">
                <div class="form-group">
                    <label class="form-label" for="<%= txtregname.ClientID %>">Full Name</label>
                    <asp:TextBox ID="txtregname" runat="server" CssClass="form-control" placeholder="e.g. Jordan Miller"></asp:TextBox>
                </div>

                <div class="form-group">
                    <label class="form-label" for="<%= txtregemail.ClientID %>">Email Address</label>
                    <asp:TextBox ID="txtregemail" runat="server" TextMode="Email" CssClass="form-control" placeholder="name@example.com"></asp:TextBox>
                </div>

                <div class="form-group">
                    <label class="form-label" for="<%= ddlrole.ClientID %>">I want to:</label>
                    <asp:DropDownList ID="ddlrole" runat="server" CssClass="form-control">
                        <asp:ListItem Value="Buyer">Buy digital assets &amp; templates (Buyer)</asp:ListItem>
                        <asp:ListItem Value="Seller">Sell my templates &amp; digital products (Seller)</asp:ListItem>
                    </asp:DropDownList>
                </div>

                <div class="form-group">
                    <label class="form-label" for="<%= txtregmobile.ClientID %>">Mobile Number</label>
                    <asp:TextBox ID="txtregmobile" runat="server" CssClass="form-control" placeholder="e.g. 9876543210"></asp:TextBox>
                </div>

                <div class="form-group">
                    <label class="form-label" for="<%= txtregcity.ClientID %>">City</label>
                    <asp:TextBox ID="txtregcity" runat="server" CssClass="form-control" placeholder="e.g. Rajkot"></asp:TextBox>
                </div>

                <div class="form-group">
                    <label class="form-label" for="<%= txtregpass.ClientID %>">Password</label>
                    <asp:TextBox ID="txtregpass" runat="server" TextMode="Password" CssClass="form-control" placeholder="Minimum 6 characters"></asp:TextBox>
                </div>

                <div class="form-group">
                    <label style="display: flex; align-items: flex-start; gap: 8px; font-size: 0.82rem; cursor: pointer; color: var(--text-secondary);">
                        <input type="checkbox" id="regAgree" checked="checked" style="margin-top: 3px; accent-color: var(--primary);" />
                        <span>I agree to ByteMarket's Terms of Service and Privacy Policy.</span>
                    </label>
                </div>

                <asp:Button ID="btnreg" runat="server" Text="Create Free Account" CssClass="btn btn-teal btn-block btn-lg" OnClick="btnreg_Click" />

                <div style="text-align: center; margin-top: 20px; font-size: 0.9rem; color: var(--text-muted);">
                    Already have an account? <a href="Login.aspx" style="color: var(--primary); font-weight: 600;">Sign In</a>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ScriptsContent" runat="server">
</asp:Content>
