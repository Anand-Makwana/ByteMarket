<%@ Page Title="Seller Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="SellerDashboard.aspx.cs" Inherits="ByteMarket.SellerDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header -->
    <div class="dash-hero dash-hero-seller">
        <div class="container">
            <div style="display: flex; align-items: center; justify-content: space-between; flex-wrap: wrap; gap: 16px;">
                <div>
                    <div style="font-size: 0.88rem; color: var(--accent-purple); font-weight: 600; margin-bottom: 4px;">Creator &amp; Vendor Hub</div>
                    <h1 style="font-size: 2.2rem; margin-bottom: 0;">Seller Dashboard</h1>
                </div>
                <div style="display: flex; gap: 10px;">
                    <button type="button" class="btn btn-primary btn-sm" onclick="switchSellerTab('add-product')">
                        + Add New Product
                    </button>
                    <a href='<%= ResolveUrl("~/Default.aspx") %>' class="btn btn-outline btn-sm">
                        Visit Public Store
                    </a>
                </div>
            </div>
        </div>
    </div>

    <div class="container section-py-sm">
        <asp:Label ID="lblSellerMsg" runat="server" Font-Bold="true" style="margin-bottom: 16px; display: block;"></asp:Label>

        <div class="dashboard-layout">
            <!-- Left Sidebar Navigation -->
            <aside class="dashboard-nav-card">
                <div class="dash-user-header">
                    <div class="dash-avatar-lg" style="background: linear-gradient(135deg, var(--accent-purple), var(--primary));"><%= SellerAvatar %></div>
                    <div>
                        <div style="font-weight: 800; color: var(--text-main); font-size: 1.1rem;"><%= SellerName %></div>
                        <div style="font-size: 0.82rem; color: var(--text-muted);"><%= SellerEmail %></div>
                        <span class="badge badge-purple" style="margin-top: 6px;">Verified Seller</span>
                    </div>
                </div>

                <ul class="dash-nav-links">
                    <li class="dash-nav-item active" onclick="switchSellerTab('overview', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.template);</script></span> Earnings Overview
                    </li>
                    <li class="dash-nav-item" onclick="switchSellerTab('add-product', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.plus);</script></span> Add New Product
                    </li>
                    <li class="dash-nav-item" onclick="switchSellerTab('products', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.cube);</script></span> My Products (<%= MyProductsCount %>)
                    </li>
                    <li class="dash-nav-item" onclick="switchSellerTab('orders', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.file);</script></span> Sales &amp; Orders (<%= UnitsSold %>)
                    </li>
                    <li class="dash-nav-item" onclick="switchSellerTab('payouts', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.bolt);</script></span> Payouts &amp; Balance
                    </li>
                </ul>
            </aside>

            <!-- Main Dashboard Area -->
            <main>
                <!-- Key Creator Metrics (Visible on Overview) -->
                <div class="dash-stats-grid" id="sellerStatsGrid">
                    <div class="stat-card">
                        <div class="stat-icon green"><script>document.write(ByteIcons.bolt);</script></div>
                        <div>
                            <div class="stat-info-title">Total Revenue (85%)</div>
                            <div class="stat-info-val">$<%= TotalRevenue.ToString("N2") %></div>
                        </div>
                    </div>
                    <div class="stat-card">
                        <div class="stat-icon purple"><script>document.write(ByteIcons.cube);</script></div>
                        <div>
                            <div class="stat-info-title">Units Sold</div>
                            <div class="stat-info-val"><%= UnitsSold %></div>
                        </div>
                    </div>
                    <div class="stat-card">
                        <div class="stat-icon teal"><script>document.write(ByteIcons.star);</script></div>
                        <div>
                            <div class="stat-info-title">Author Rating</div>
                            <div class="stat-info-val">5.0 / 5</div>
                        </div>
                    </div>
                    <div class="stat-card">
                        <div class="stat-icon orange"><script>document.write(ByteIcons.key);</script></div>
                        <div>
                            <div class="stat-info-title">Available Payout</div>
                            <div class="stat-info-val">$<%= PendingPayout.ToString("N2") %></div>
                        </div>
                    </div>
                </div>

                <!-- Tab 1: Overview -->
                <div id="seller-overview" class="seller-tab-panel">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <h3 style="font-size: 1.25rem;">Active Marketplace Listings</h3>
                            <button type="button" class="btn btn-outline btn-sm" onclick="switchSellerTab('products')">Manage All</button>
                        </div>
                        <table class="dash-table">
                            <thead>
                                <tr>
                                    <th>Product ID</th>
                                    <th>Title</th>
                                    <th>Category</th>
                                    <th>Price</th>
                                    <th>Status</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptOverviewProducts" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td style="font-weight: 700;">#<%# Eval("Product_Id") %></td>
                                            <td style="font-weight: 600;"><%# Eval("Title") %></td>
                                            <td><%# Eval("Category") %></td>
                                            <td style="font-weight: 700;">$<%# Eval("Price", "{0:N2}") %></td>
                                            <td>
                                                <span class='<%# Eval("Status").ToString() == "Approved" ? "badge badge-teal" : "badge badge-purple" %>'>
                                                    <%# Eval("Status") %>
                                                </span>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>

                    <div class="dash-card">
                        <div class="dash-card-header">
                            <h3 style="font-size: 1.25rem;">Recent Customer Purchases</h3>
                            <button type="button" class="btn btn-outline btn-sm" onclick="switchSellerTab('orders')">View All Sales</button>
                        </div>
                        <table class="dash-table">
                            <thead>
                                <tr>
                                    <th>Order #</th>
                                    <th>Customer</th>
                                    <th>Product Item</th>
                                    <th>Your Earnings (85%)</th>
                                    <th>Date</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptOverviewSales" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td style="font-weight: 700; color: var(--text-main);">#BM-<%# Eval("Order_Id") %></td>
                                            <td style="font-weight: 600;"><%# Eval("CustomerName") %></td>
                                            <td><%# Eval("Title") %></td>
                                            <td style="font-weight: 700; color: var(--accent-teal);">$<%# Eval("Royalty", "{0:N2}") %></td>
                                            <td style="color: var(--text-muted); font-size: 0.85rem;"><%# Eval("OrderDate", "{0:MMM dd, yyyy}") %></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </div>

                <!-- Tab 2: Add Product Form -->
                <div id="seller-add-product" class="seller-tab-panel" style="display: none;">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <div>
                                <h3 style="font-size: 1.3rem;">Upload &amp; Publish New Digital Product</h3>
                                <p style="font-size: 0.9rem; color: var(--text-muted); margin-bottom: 0;">Fill in the product details to add your digital asset to the marketplace.</p>
                            </div>
                        </div>

                        <div>
                            <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 20px;">
                                <div class="form-group" style="grid-column: 1 / -1;">
                                    <label class="form-label">Product Title *</label>
                                    <asp:TextBox ID="txtProdTitle" runat="server" CssClass="form-control" placeholder="e.g. HyperFlow - SaaS Dashboard UI Kit"></asp:TextBox>
                                </div>

                                <div class="form-group">
                                    <label class="form-label">Category *</label>
                                    <asp:DropDownList ID="ddlCategory" runat="server" CssClass="form-control">
                                        <asp:ListItem Value="UI Kits">UI Kits &amp; Design</asp:ListItem>
                                        <asp:ListItem Value="Website Templates">Website Templates</asp:ListItem>
                                        <asp:ListItem Value="Icons">Icon Packs</asp:ListItem>
                                        <asp:ListItem Value="3D Graphics">3D &amp; Graphics</asp:ListItem>
                                        <asp:ListItem Value="CMS & Themes">CMS &amp; Themes</asp:ListItem>
                                    </asp:DropDownList>
                                </div>

                                <div class="form-group">
                                    <label class="form-label">Selling Price (USD $) *</label>
                                    <asp:TextBox ID="txtProdPrice" runat="server" CssClass="form-control" Text="29.00"></asp:TextBox>
                                </div>

                                <div class="form-group" style="grid-column: 1 / -1;">
                                    <label class="form-label">Product Description</label>
                                    <asp:TextBox ID="txtProdDesc" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control" placeholder="Describe the features, screens, and technologies included in this asset..."></asp:TextBox>
                                </div>
                            </div>

                            <div style="margin-top: 24px; padding-top: 20px; border-top: 1px solid var(--border-color); display: flex; justify-content: flex-end; gap: 12px;">
                                <button type="button" class="btn btn-secondary" onclick="switchSellerTab('products')">Cancel</button>
                                <asp:Button ID="btnPublishProduct" runat="server" Text="Publish Product Now" CssClass="btn btn-primary btn-lg" OnClick="btnPublishProduct_Click" />
                            </div>
                        </div>
                    </div>
                </div>

                <!-- Tab 3: My Products -->
                <div id="seller-products" class="seller-tab-panel" style="display: none;">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <div>
                                <h3 style="font-size: 1.3rem;">All My Digital Products</h3>
                                <p style="font-size: 0.9rem; color: var(--text-muted); margin-bottom: 0;">Real-time management of your catalog inventory and status.</p>
                            </div>
                            <button type="button" class="btn btn-primary btn-sm" onclick="switchSellerTab('add-product')">+ Add Product</button>
                        </div>

                        <table class="dash-table">
                            <thead>
                                <tr>
                                    <th>ID</th>
                                    <th>Product Title</th>
                                    <th>Category</th>
                                    <th>Price</th>
                                    <th>Status</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptMyProducts" runat="server" OnItemCommand="rptMyProducts_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td style="font-weight: 700;">#<%# Eval("Product_Id") %></td>
                                            <td style="font-weight: 600;"><%# Eval("Title") %></td>
                                            <td><%# Eval("Category") %></td>
                                            <td style="font-weight: 700;">$<%# Eval("Price", "{0:N2}") %></td>
                                            <td>
                                                <span class='<%# Eval("Status").ToString() == "Approved" ? "badge badge-teal" : "badge badge-purple" %>'>
                                                    <%# Eval("Status") %>
                                                </span>
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="btnDeleteProd" runat="server" CommandName="DeleteProd" CommandArgument='<%# Eval("Product_Id") %>' CssClass="remove-btn" ToolTip="Delete Product" OnClientClick="return confirm('Are you sure you want to delete this product?');" style="color: var(--danger); text-decoration: none;">
                                                    &#10005; Delete
                                                </asp:LinkButton>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </div>

                <!-- Tab 4: Sales & Orders -->
                <div id="seller-orders" class="seller-tab-panel" style="display: none;">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <h3 style="font-size: 1.3rem;">Customer Order Stream</h3>
                        </div>
                        <table class="dash-table">
                            <thead>
                                <tr>
                                    <th>Order ID</th>
                                    <th>Customer</th>
                                    <th>Item Purchased</th>
                                    <th>Gross Price</th>
                                    <th>Your Royalty (85%)</th>
                                    <th>Date</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptSalesOrders" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td style="font-weight: 700; color: var(--text-main);">#BM-<%# Eval("Order_Id") %></td>
                                            <td style="font-weight: 600;"><%# Eval("CustomerName") %></td>
                                            <td><%# Eval("Title") %></td>
                                            <td style="font-weight: 700;">$<%# Eval("GrossPrice", "{0:N2}") %></td>
                                            <td style="font-weight: 700; color: var(--accent-teal);">$<%# Eval("Royalty", "{0:N2}") %></td>
                                            <td style="color: var(--text-muted); font-size: 0.85rem;"><%# Eval("OrderDate", "{0:MMM dd, yyyy}") %></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </div>

                <!-- Tab 5: Payouts -->
                <div id="seller-payouts" class="seller-tab-panel" style="display: none;">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <h3 style="font-size: 1.3rem;">Earnings &amp; Payout Information</h3>
                        </div>
                        <div style="background: var(--bg-subtle); border: 1px solid var(--border-color); border-radius: var(--radius-lg); padding: 24px; margin-bottom: 24px;">
                            <div style="display: flex; justify-content: space-between; align-items: center; flex-wrap: wrap; gap: 16px;">
                                <div>
                                    <div style="font-size: 0.88rem; color: var(--text-muted);">Available for Withdrawal</div>
                                    <div style="font-size: 2.2rem; font-weight: 900; color: var(--accent-teal);">$<%= PendingPayout.ToString("N2") %></div>
                                    <div style="font-size: 0.82rem; color: var(--text-muted); margin-top: 4px;">Payouts are processed automatically every month or upon request.</div>
                                </div>
                                <asp:Button ID="btnRequestPayout" runat="server" Text="Request Instant Payout" CssClass="btn btn-teal btn-lg" OnClick="btnRequestPayout_Click" />
                            </div>
                        </div>

                        <h4 style="font-size: 1.05rem; margin-bottom: 12px;">Payout Request History</h4>
                        <table class="dash-table">
                            <thead>
                                <tr>
                                    <th>Payout #</th>
                                    <th>Amount</th>
                                    <th>Requested On</th>
                                    <th>Paid On</th>
                                    <th>Status</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptSellerPayouts" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td style="font-weight: 700;">#PAY-<%# Eval("Payout_Id") %></td>
                                            <td style="font-weight: 700; color: var(--accent-teal);">$<%# Eval("Amount", "{0:N2}") %></td>
                                            <td style="color: var(--text-muted); font-size: 0.85rem;"><%# Eval("RequestedAt", "{0:MMM dd, yyyy}") %></td>
                                            <td style="color: var(--text-muted); font-size: 0.85rem;">
                                                <%# Eval("PaidAt") == DBNull.Value ? "-" : Convert.ToDateTime(Eval("PaidAt")).ToString("MMM dd, yyyy") %>
                                            </td>
                                            <td>
                                                <span class='<%# Eval("Status").ToString() == "Paid" ? "badge badge-teal" : (Eval("Status").ToString() == "Pending" ? "badge badge-purple" : "badge badge-danger") %>'>
                                                    <%# Eval("Status") %>
                                                </span>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </div>
            </main>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ScriptsContent" runat="server">
    <script>
        function switchSellerTab(tabName, itemEl) {
            document.querySelectorAll('.seller-tab-panel').forEach(p => p.style.display = 'none');
            const target = document.getElementById('seller-' + tabName);
            if (target) target.style.display = 'block';

            // Show Stats only on Overview tab
            const stats = document.getElementById('sellerStatsGrid');
            if (stats) {
                stats.style.display = (tabName === 'overview') ? 'grid' : 'none';
            }

            if (itemEl) {
                document.querySelectorAll('.dash-nav-item').forEach(i => i.classList.remove('active'));
                itemEl.classList.add('active');
            } else {
                const navMap = {
                    'overview': 0,
                    'add-product': 1,
                    'products': 2,
                    'orders': 3,
                    'payouts': 4
                };
                const items = document.querySelectorAll('.dash-nav-item');
                if (navMap[tabName] !== undefined && items[navMap[tabName]]) {
                    items.forEach(i => i.classList.remove('active'));
                    items[navMap[tabName]].classList.add('active');
                }
            }
        }

        document.addEventListener('DOMContentLoaded', function () {
            const urlParams = new URLSearchParams(window.location.search);
            const tabParam = urlParams.get('tab');
            if (tabParam) {
                switchSellerTab(tabParam);
            }
        });
    </script>
</asp:Content>
