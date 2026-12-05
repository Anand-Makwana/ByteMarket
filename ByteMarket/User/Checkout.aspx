<%@ Page Title="Checkout" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="Checkout.aspx.cs" Inherits="ByteMarket.Checkout" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <style>
        .pay-option-card {
            display: flex;
            align-items: center;
            gap: 12px;
            padding: 14px 18px;
            border: 1px solid var(--border-color);
            border-radius: var(--radius-md);
            cursor: pointer;
            background: #ffffff;
            transition: all var(--transition-fast);
        }
        .pay-option-card:hover {
            border-color: var(--primary);
            background: var(--bg-subtle);
        }
        .pay-option-card.selected {
            border-color: var(--primary);
            background: rgba(99, 102, 241, 0.05);
            box-shadow: 0 0 0 1px var(--primary);
        }
    </style>
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Breadcrumb & Header -->
    <div style="background-color: var(--bg-subtle); border-bottom: 1px solid var(--border-color); padding: 32px 0;">
        <div class="container">
            <div style="display: flex; align-items: center; gap: 8px; font-size: 0.88rem; color: var(--text-muted); margin-bottom: 8px;">
                <a href='<%= ResolveUrl("~/Default.aspx") %>'>Home</a>
                <span>/</span>
                <a href='<%= ResolveUrl("~/User/Cart.aspx") %>'>Shopping Cart</a>
                <span>/</span>
                <span style="color: var(--text-main); font-weight: 600;">Checkout</span>
            </div>
            <h1 style="font-size: 2.2rem; margin-bottom: 6px;">Secure Checkout</h1>
            <p style="color: var(--text-muted); font-size: 1rem; margin-bottom: 0;">
                Review your billing information and complete your digital purchase.
            </p>
        </div>
    </div>

    <div class="container section-py-sm">
        <asp:Label ID="lblCheckoutMsg" runat="server" Font-Bold="true"></asp:Label>

        <div style="display: grid; grid-template-columns: 1.5fr 1fr; gap: 32px; align-items: start;">
            <!-- Left: Billing & Payment Info -->
            <div class="dash-card">
                <div class="dash-card-header">
                    <h3 style="font-size: 1.3rem;">Billing Details</h3>
                </div>

                <div>
                    <div class="form-group" style="margin-bottom: 16px;">
                        <label class="form-label">Full Name</label>
                        <asp:TextBox ID="txtBillingName" runat="server" CssClass="form-control"></asp:TextBox>
                    </div>

                    <div class="form-group" style="margin-bottom: 16px;">
                        <label class="form-label">Email Address (For Instant Download Delivery)</label>
                        <asp:TextBox ID="txtBillingEmail" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                    </div>

                    <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 16px; margin-bottom: 16px;">
                        <div class="form-group">
                            <label class="form-label">Phone / Mobile</label>
                            <asp:TextBox ID="txtBillingPhone" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                        <div class="form-group">
                            <label class="form-label">City</label>
                            <asp:TextBox ID="txtBillingCity" runat="server" CssClass="form-control"></asp:TextBox>
                        </div>
                    </div>

                    <h4 style="font-size: 1.1rem; margin: 24px 0 14px 0;">Select Payment Method</h4>
                    <div style="display: flex; flex-direction: column; gap: 12px; margin-bottom: 24px;">
                        <!-- Option 1: UPI -->
                        <label class="pay-option-card selected" id="optUpi">
                            <input type="radio" name="payOption" value="UPI" checked="checked" onclick="selectPayMethod('upi')" style="accent-color: var(--primary);" />
                            <div style="flex: 1;">
                                <div style="font-weight: 700; color: var(--text-main);">UPI (Google Pay, PhonePe, Paytm, BHIM)</div>
                                <div style="font-size: 0.8rem; color: var(--text-muted);">Instant zero-fee payment using UPI ID or QR</div>
                            </div>
                        </label>

                        <!-- UPI Input Box (visible by default) -->
                        <div id="upiDetailsBox" style="padding: 12px 16px; background: var(--bg-subtle); border: 1px solid var(--border-color); border-radius: var(--radius-sm); margin-top: -6px;">
                            <label class="form-label" style="font-size: 0.82rem;">Enter your UPI ID / VPA</label>
                            <asp:TextBox ID="txtUpiId" runat="server" CssClass="form-control" placeholder="username@okhdfcbank / mobile@upi" Text="anand@upi"></asp:TextBox>
                        </div>

                        <!-- Option 2: Cards -->
                        <label class="pay-option-card" id="optCard">
                            <input type="radio" name="payOption" value="Card" onclick="selectPayMethod('card')" style="accent-color: var(--primary);" />
                            <div style="flex: 1;">
                                <div style="font-weight: 700; color: var(--text-main);">Credit / Debit Card</div>
                                <div style="font-size: 0.8rem; color: var(--text-muted);">Visa, MasterCard, RuPay, Maestro</div>
                            </div>
                        </label>

                        <!-- Option 3: Net Banking -->
                        <label class="pay-option-card" id="optNetBanking">
                            <input type="radio" name="payOption" value="NetBanking" onclick="selectPayMethod('netbanking')" style="accent-color: var(--primary);" />
                            <div style="flex: 1;">
                                <div style="font-weight: 700; color: var(--text-main);">Net Banking</div>
                                <div style="font-size: 0.8rem; color: var(--text-muted);">HDFC, ICICI, SBI, Axis &amp; all major banks</div>
                            </div>
                        </label>
                    </div>

                    <asp:Button ID="btnConfirmOrder" runat="server" Text="Pay & Complete Order" CssClass="btn btn-primary" Width="100%" Style="padding: 14px; font-size: 1.05rem;" OnClick="btnConfirmOrder_Click" />
                </div>
            </div>

            <!-- Right: Order Summary -->
            <div class="cart-summary-card">
                <h3 style="font-size: 1.2rem; margin-bottom: 20px;">Items in Order</h3>

                <asp:Repeater ID="rptCheckoutItems" runat="server">
                    <ItemTemplate>
                        <div style="display: flex; justify-content: space-between; align-items: center; padding: 10px 0; border-bottom: 1px solid var(--border-color); font-size: 0.92rem;">
                            <div>
                                <div style="font-weight: 600;"><%# Eval("Title") %></div>
                                <div style="font-size: 0.8rem; color: var(--text-muted);"><%# Eval("Category") %> &bull; <%# Eval("License") %> &bull; Qty: <%# Eval("Quantity") %></div>
                            </div>
                            <div style="font-weight: 700;">
                                $<%# (Convert.ToDecimal(Eval("Price")) * Convert.ToInt32(Eval("Quantity"))).ToString("N2") %>
                            </div>
                        </div>
                    </ItemTemplate>
                </asp:Repeater>

                <div style="margin-top: 16px; padding-bottom: 14px; border-bottom: 1px solid var(--border-color);">
                    <label class="form-label" style="font-size: 0.85rem;">Have a Promo Code?</label>
                    <div style="display: flex; gap: 8px;">
                        <asp:TextBox ID="txtPromoCode" runat="server" CssClass="form-control" placeholder="Enter code (e.g. BYTE30)"></asp:TextBox>
                        <asp:Button ID="btnApplyPromo" runat="server" Text="Apply" CssClass="btn btn-outline btn-sm" OnClick="btnApplyPromo_Click" CausesValidation="false" />
                    </div>
                    <asp:Label ID="lblPromoMsg" runat="server" style="font-size: 0.82rem; display: block; margin-top: 6px;"></asp:Label>
                </div>

                <div class="summary-line" style="margin-top: 16px;">
                    <span>Subtotal</span>
                    <span style="font-weight: 700;">$<asp:Label ID="lblSubtotal" runat="server" Text="0.00"></asp:Label></span>
                </div>
                <div class="summary-line">
                    <span>Discount</span>
                    <span style="color: var(--accent-teal); font-weight: 700;">-$<asp:Label ID="lblDiscount" runat="server" Text="0.00"></asp:Label></span>
                </div>
                <div class="summary-line">
                    <span>Tax & Licensing</span>
                    <span style="color: var(--text-muted);">$0.00</span>
                </div>
                <div class="dropdown-divider" style="margin: 16px 0;"></div>
                <div class="summary-line" style="font-size: 1.2rem; font-weight: 800; color: var(--text-main);">
                    <span>Total Amount</span>
                    <span>$<asp:Label ID="lblTotal" runat="server" Text="0.00"></asp:Label></span>
                </div>
            </div>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ScriptsContent" runat="server">
    <script>
        function selectPayMethod(method) {
            document.querySelectorAll('.pay-option-card').forEach(c => c.classList.remove('selected'));
            const upiBox = document.getElementById('upiDetailsBox');
            if (method === 'upi') {
                document.getElementById('optUpi').classList.add('selected');
                if (upiBox) upiBox.style.display = 'block';
            } else if (method === 'card') {
                document.getElementById('optCard').classList.add('selected');
                if (upiBox) upiBox.style.display = 'none';
            } else {
                document.getElementById('optNetBanking').classList.add('selected');
                if (upiBox) upiBox.style.display = 'none';
            }
        }
    </script>
</asp:Content>
