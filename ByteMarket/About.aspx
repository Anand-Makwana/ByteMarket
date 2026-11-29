<%@ Page Title="About Us" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="About.aspx.cs" Inherits="ByteMarket.About" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <div style="background-color: var(--bg-subtle); border-bottom: 1px solid var(--border-color); padding: 48px 0; text-align: center;">
        <div class="container">
            <span class="badge badge-purple" style="margin-bottom: 12px; font-size: 0.85rem;">About ByteMarket</span>
            <h1 style="font-size: 2.5rem; margin-bottom: 12px; font-weight: 800;">Connecting Creators & Builders</h1>
            <p style="color: var(--text-muted); max-width: 650px; margin: 0 auto; font-size: 1.05rem; line-height: 1.6;">
                ByteMarket is a curated digital marketplace designed for developers, designers, and entrepreneurs to discover, buy, and sell high-quality digital assets.
            </p>
        </div>
    </div>

    <div class="container section-py">
        <div style="display: grid; grid-template-columns: repeat(auto-fit, minmax(280px, 1fr)); gap: 24px; margin-bottom: 48px;">
            <div class="stat-card" style="padding: 28px; flex-direction: column; align-items: flex-start;">
                <div class="stat-icon purple" style="margin-bottom: 16px;"><script>document.write(ByteIcons.bolt);</script></div>
                <h3 style="font-size: 1.25rem; margin-bottom: 8px;">Instant Access</h3>
                <p style="color: var(--text-muted); font-size: 0.92rem; line-height: 1.6;">
                    All purchased digital products come with instant downloads, clear licenses, and lifetime updates directly in your dashboard.
                </p>
            </div>

            <div class="stat-card" style="padding: 28px; flex-direction: column; align-items: flex-start;">
                <div class="stat-icon teal" style="margin-bottom: 16px;"><script>document.write(ByteIcons.shield);</script></div>
                <h3 style="font-size: 1.25rem; margin-bottom: 8px;">Curated Quality</h3>
                <p style="color: var(--text-muted); font-size: 0.92rem; line-height: 1.6;">
                    Every website template, UI kit, and icon pack submitted by authors undergoes quality reviews before being listed.
                </p>
            </div>

            <div class="stat-card" style="padding: 28px; flex-direction: column; align-items: flex-start;">
                <div class="stat-icon green" style="margin-bottom: 16px;"><script>document.write(ByteIcons.check);</script></div>
                <h3 style="font-size: 1.25rem; margin-bottom: 8px;">Fair Creator Payouts</h3>
                <p style="color: var(--text-muted); font-size: 0.92rem; line-height: 1.6;">
                    We empower independent digital creators worldwide with transparent commissions and easy sales management.
                </p>
            </div>
        </div>

        <div style="background: var(--bg-subtle); border: 1px solid var(--border-color); border-radius: var(--radius-xl); padding: 40px; text-align: center;">
            <h2 style="font-size: 1.8rem; margin-bottom: 12px;">Ready to Explore?</h2>
            <p style="color: var(--text-muted); max-width: 500px; margin: 0 auto 24px auto;">
                Find the perfect design asset or template for your next project today.
            </p>
            <a href='<%= ResolveUrl("~/Products.aspx") %>' class="btn btn-primary">Browse Marketplace</a>
        </div>
    </div>
</asp:Content>
