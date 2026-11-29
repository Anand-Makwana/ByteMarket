<%@ Page Title="Shopping Cart" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Cart.aspx.cs" Inherits="ByteMarket.Cart" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb & Header -->
    <div style="background-color: var(--bg-subtle); border-bottom: 1px solid var(--border-color); padding: 32px 0;">
        <div class="container">
            <div style="display: flex; align-items: center; gap: 8px; font-size: 0.88rem; color: var(--text-muted); margin-bottom: 8px;">
                <a href='<%= ResolveUrl("~/Default.aspx") %>'>Home</a>
                <span>/</span>
                <span style="color: var(--text-main); font-weight: 600;">Shopping Cart</span>
            </div>
            <h1 style="font-size: 2.2rem; margin-bottom: 6px;">Your Shopping Cart</h1>
            <p style="color: var(--text-muted); font-size: 1rem; margin-bottom: 0;">
                Review your selected digital products and order summary.
            </p>
        </div>
    </div>

    <div class="container section-py-sm">
        <asp:Label ID="lblMsg" runat="server" Font-Bold="true"></asp:Label>

        <asp:Panel ID="pnlCart" runat="server">
            <div class="cart-layout">
                <!-- Left: Items Table -->
                <div>
                    <div class="cart-table-card">
                        <table class="cart-table">
                            <thead>
                                <tr>
                                    <th>Product Details</th>
                                    <th>Unit Price</th>
                                    <th>Quantity</th>
                                    <th>Subtotal</th>
                                    <th>Action</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptCart" runat="server" OnItemCommand="rptCart_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td>
                                                <div class="cart-item-info">
                                                    <img src='<%# GetProductImage(Eval("Product_Id")) %>' alt='<%# Eval("Title") %>' style="width: 75px; height: 52px; object-fit: cover; border-radius: var(--radius-sm); border: 1px solid var(--border-color);" />
                                                    <div>
                                                        <div class="cart-item-title">
                                                            <a href='<%# ResolveUrl("~/ProductDetails.aspx?id=" + Eval("Product_Id")) %>'>
                                                                <%# Eval("Title") %>
                                                            </a>
                                                        </div>
                                                        <div class="cart-item-meta"><%# Eval("Category") %> &bull; <span class="badge badge-purple" style="font-size: 0.72rem;"><%# Eval("License") %></span></div>
                                                    </div>
                                                </div>
                                            </td>
                                            <td style="font-weight: 700; color: var(--text-main);">$<%# Eval("Price", "{0:N2}") %></td>
                                            <td>
                                                <div class="qty-control" style="display: flex; align-items: center; gap: 4px;">
                                                    <asp:LinkButton ID="btnDec" runat="server" CommandName="DecreaseQty" CommandArgument='<%# Eval("Cart_Id") %>' CssClass="qty-btn" style="text-decoration: none; display: inline-flex; align-items: center; justify-content: center;">-</asp:LinkButton>
                                                    <span class="qty-input" style="display: inline-block; line-height: 32px; font-weight: 700; min-width: 24px; text-align: center;"><%# Eval("Quantity") %></span>
                                                    <asp:LinkButton ID="btnInc" runat="server" CommandName="IncreaseQty" CommandArgument='<%# Eval("Cart_Id") %>' CssClass="qty-btn" style="text-decoration: none; display: inline-flex; align-items: center; justify-content: center;">+</asp:LinkButton>
                                                </div>
                                            </td>
                                            <td style="font-weight: 800; color: var(--text-main); font-size: 1.05rem;">
                                                $<%# (Convert.ToDecimal(Eval("Price")) * Convert.ToInt32(Eval("Quantity"))).ToString("N2") %>
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="btnRemove" runat="server" CommandName="RemoveItem" CommandArgument='<%# Eval("Cart_Id") %>' CssClass="remove-btn" ToolTip="Remove Item" style="color: var(--danger); font-size: 1.1rem; text-decoration: none;">
                                                    &#10005;
                                                </asp:LinkButton>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </div>

                <!-- Right: Summary Card -->
                <div>
                    <div class="cart-summary-card">
                        <h3 style="font-size: 1.2rem; margin-bottom: 20px;">Order Summary</h3>
                        <div class="summary-line">
                            <span>Subtotal</span>
                            <span style="font-weight: 700;">$<asp:Label ID="lblSubtotal" runat="server" Text="0.00"></asp:Label></span>
                        </div>
                        <div class="summary-line">
                            <span>Taxes / Fees</span>
                            <span style="color: var(--text-muted);">$0.00</span>
                        </div>
                        <div class="dropdown-divider" style="margin: 16px 0;"></div>
                        <div class="summary-line" style="font-size: 1.15rem; font-weight: 800; color: var(--text-main);">
                            <span>Total Amount</span>
                            <span>$<asp:Label ID="lblTotal" runat="server" Text="0.00"></asp:Label></span>
                        </div>
                        <asp:Button ID="btnCheckout" runat="server" Text="Proceed to Checkout" CssClass="btn btn-primary" Width="100%" Style="margin-top: 24px;" OnClick="btnCheckout_Click" />
                    </div>
                </div>
            </div>
        </asp:Panel>

        <!-- Empty Cart Panel -->
        <asp:Panel ID="pnlEmptyCart" runat="server" Visible="false" style="text-align: center; padding: 70px 20px; background: #ffffff; border: 1px dashed var(--border-color); border-radius: var(--radius-xl); max-width: 680px; margin: 0 auto;">
            <div style="width: 80px; height: 80px; margin: 0 auto 20px auto; background: var(--bg-subtle); color: var(--text-muted); border-radius: 50%; display: flex; align-items: center; justify-content: center; font-size: 2rem;">
                &#128722;
            </div>
            <h2 style="margin-bottom: 10px;">Your Shopping Cart is Empty</h2>
            <p style="color: var(--text-muted); max-width: 440px; margin: 0 auto 28px auto;">
                You haven't added any digital products to your cart yet. Explore our marketplace and pick what you need!
            </p>
            <a href='<%= ResolveUrl("~/Products.aspx") %>' class="btn btn-primary btn-lg">Browse Products</a>
        </asp:Panel>
    </div>
</asp:Content>
