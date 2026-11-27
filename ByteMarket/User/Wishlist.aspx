<%@ Page Title="My Wishlist" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Wishlist.aspx.cs" Inherits="ByteMarket.Wishlist" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb & Header -->
    <div style="background-color: var(--bg-subtle); border-bottom: 1px solid var(--border-color); padding: 32px 0;">
        <div class="container">
            <div style="display: flex; align-items: center; gap: 8px; font-size: 0.88rem; color: var(--text-muted); margin-bottom: 8px;">
                <a href='<%= ResolveUrl("~/Default.aspx") %>'>Home</a>
                <span>/</span>
                <span style="color: var(--text-main); font-weight: 600;">Saved Wishlist</span>
            </div>
            <h1 style="font-size: 2.2rem; margin-bottom: 6px;">Your Saved Wishlist</h1>
            <p style="color: var(--text-muted); font-size: 1rem; margin-bottom: 0;">
                Keep track of templates, UI kits, and design assets you want to purchase later.
            </p>
        </div>
    </div>

    <div class="container section-py-sm">
        <div style="display: flex; justify-content: space-between; align-items: center; margin-bottom: 24px; flex-wrap: wrap; gap: 14px;">
            <div>
                You have <strong style="color: var(--text-main);"><asp:Label ID="lblWishCount" runat="server" Text="0"></asp:Label></strong> items saved in your wishlist.
            </div>
            <div style="display: flex; gap: 10px;">
                <a href='<%= ResolveUrl("~/Products.aspx") %>' class="btn btn-outline btn-sm">Explore More Products</a>
            </div>
        </div>

        <asp:Label ID="lblMsg" runat="server" Font-Bold="true"></asp:Label>

        <!-- Dynamic Repeater for Wishlist Items -->
        <asp:Repeater ID="rptWishlist" runat="server" OnItemCommand="rptWishlist_ItemCommand">
            <HeaderTemplate>
                <div class="products-grid">
            </HeaderTemplate>
            <ItemTemplate>
                <div class="product-card">
                    <div class="product-thumb">
                        <div style="height: 180px; background: linear-gradient(135deg, #4f46e5, #06b6d4); display: flex; align-items: center; justify-content: center; color: #ffffff; font-weight: 800; font-size: 1.1rem; padding: 15px; text-align: center;">
                            <%# Eval("Title") %>
                        </div>
                        <div class="thumb-actions">
                            <asp:LinkButton ID="btnRemove" runat="server" CommandName="RemoveWish" CommandArgument='<%# Eval("Wishlist_Id") %>' CssClass="action-icon-btn active" ToolTip="Remove from Wishlist" style="background: rgba(239, 68, 68, 0.9); color: white;">
                                &#10005;
                            </asp:LinkButton>
                        </div>
                        <span class="category-tag-badge"><%# Eval("Category") %></span>
                    </div>
                    <div class="product-content">
                        <h3 class="product-title" style="font-size: 1rem; margin-bottom: 8px;">
                            <a href='<%# ResolveUrl("~/ProductDetails.aspx?id=" + Eval("Product_Id")) %>'>
                                <%# Eval("Title") %>
                            </a>
                        </h3>
                        <div class="product-meta-row" style="margin-top: 12px; display: flex; justify-content: space-between; align-items: center;">
                            <div class="product-price">
                                $<%# Eval("Price", "{0:N2}") %>
                            </div>
                            <asp:LinkButton ID="btnAddToCart" runat="server" CommandName="AddToCart" CommandArgument='<%# Eval("Product_Id") %>' CssClass="btn btn-primary btn-sm">
                                Add to Cart
                            </asp:LinkButton>
                        </div>
                    </div>
                </div>
            </ItemTemplate>
            <FooterTemplate>
                </div>
            </FooterTemplate>
        </asp:Repeater>

        <!-- Empty Wishlist State -->
        <asp:Panel ID="pnlEmpty" runat="server" Visible="false" style="text-align: center; padding: 70px 20px; background: #ffffff; border: 1px dashed var(--border-color); border-radius: var(--radius-xl); max-width: 680px; margin: 0 auto;">
            <div style="width: 80px; height: 80px; margin: 0 auto 20px auto; background: var(--danger-light); color: var(--danger); border-radius: 50%; display: flex; align-items: center; justify-content: center; font-size: 2rem;">
                &hearts;
            </div>
            <h2 style="margin-bottom: 10px;">Your Wishlist is Empty</h2>
            <p style="color: var(--text-muted); max-width: 440px; margin: 0 auto 28px auto;">
                Explore thousands of website templates, 3D graphics, and icon packs to save items here.
            </p>
            <a href='<%= ResolveUrl("~/Products.aspx") %>' class="btn btn-primary btn-lg">Browse Products</a>
        </asp:Panel>
    </div>
</asp:Content>
