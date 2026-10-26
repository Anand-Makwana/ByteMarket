<%@ Page Title="Sign In" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Login.aspx.cs" Inherits="ByteMarket.Login" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb & Header -->
    <div style="background-color: var(--bg-subtle); border-bottom: 1px solid var(--border-color); padding: 28px 0;">
        <div class="container" style="text-align: center;">
            <h1 style="font-size: 2.2rem; margin-bottom: 6px;">Sign In to ByteMarket</h1>
            <p style="color: var(--text-muted); font-size: 1rem; margin-bottom: 0;">
                Access your digital purchases, licenses, or creator earnings.
            </p>
        </div>
    </div>

    <div class="container section-py-sm">
        <div class="auth-wrapper">
            <!-- Form: Sign In -->
            <div id="loginFormPanel">
                <div class="form-group">
                    <label class="form-label" for="<%= txteml.ClientID %>">Email Address</label>
                    <asp:TextBox ID="txteml" runat="server" TextMode="Email" CssClass="form-control" placeholder="name@example.com"></asp:TextBox>
                </div>

                <div class="form-group">
                    <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 6px;">
                        <label class="form-label" for="<%= txtpass.ClientID %>" style="margin-bottom: 0;">Password</label>
                        <a href="#" onclick="alert('Password reset link sent to your email.'); return false;" style="font-size: 0.82rem;">Forgot password?</a>
                    </div>
                    <asp:TextBox ID="txtpass" runat="server" TextMode="Password" CssClass="form-control" placeholder="••••••••"></asp:TextBox>
                </div>

                <div style="display: flex; align-items: center; justify-content: space-between; margin-bottom: 24px;">
                    <label style="display: flex; align-items: center; gap: 8px; font-size: 0.88rem; cursor: pointer; color: var(--text-secondary);">
                        <input type="checkbox" id="rememberMe" checked="checked" style="accent-color: var(--primary);" />
                        <span>Remember this device</span>
                    </label>
                </div>

                <asp:Button ID="btnlogin" runat="server" Text="Sign In to ByteMarket" CssClass="btn btn-primary btn-block btn-lg" OnClick="btnlogin_Click" />

                <div style="text-align: center; margin-top: 20px; font-size: 0.9rem; color: var(--text-muted);">
                    Don't have an account? <a href="Register.aspx" style="color: var(--primary); font-weight: 600;">Create Account</a>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ScriptsContent" runat="server">
</asp:Content>
