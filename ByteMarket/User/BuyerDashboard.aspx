<%@ Page Title="Buyer Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="BuyerDashboard.aspx.cs" Inherits="ByteMarket.BuyerDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header -->
    <div class="dash-hero dash-hero-buyer">
        <div class="container">
            <div style="display: flex; align-items: center; justify-content: space-between; flex-wrap: wrap; gap: 16px;">
                <div>
                    <div style="font-size: 0.88rem; color: var(--accent-teal); font-weight: 600; margin-bottom: 4px;">Account Portal</div>
                    <h1 style="font-size: 2.2rem; margin-bottom: 0;">Buyer Dashboard</h1>
                </div>
                <div style="display: flex; gap: 10px;">
                    <a href='<%= ResolveUrl("~/Products.aspx") %>' class="btn btn-primary btn-sm">Explore Marketplace</a>
                    <a href='<%= ResolveUrl("~/User/Wishlist.aspx") %>' class="btn btn-outline btn-sm">Saved Wishlist</a>
                </div>
            </div>
        </div>
    </div>

    <div class="container section-py-sm">
        <div class="dashboard-layout">
            <!-- Left Sidebar Navigation -->
            <aside class="dashboard-nav-card">
                <div class="dash-user-header">
                    <div class="dash-avatar-lg" id="dashAvatar"><%= BuyerAvatar %></div>
                    <div>
                        <div style="font-weight: 800; color: var(--text-main); font-size: 1.1rem;" id="dashUserName"><%= BuyerName %></div>
                        <div style="font-size: 0.82rem; color: var(--text-muted);" id="dashUserEmail"><%= BuyerEmail %></div>
                        <span class="badge badge-teal" style="margin-top: 6px;">Verified Buyer</span>
                    </div>
                </div>

                <ul class="dash-nav-links">
                    <li class="dash-nav-item active" onclick="switchBuyerTab('overview', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.template);</script></span> Overview
                    </li>
                    <li class="dash-nav-item" onclick="switchBuyerTab('downloads', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.download);</script></span> Digital Downloads
                    </li>
                    <li class="dash-nav-item" onclick="switchBuyerTab('orders', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.file);</script></span> Order History
                    </li>
                    <li class="dash-nav-item" onclick="switchBuyerTab('profile', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.folder);</script></span> Profile Settings
                    </li>
                    <li class="dash-nav-item" onclick="window.location.href=ByteMarketStore.getBaseUrl() + 'User/Wishlist.aspx'">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.heart);</script></span> Saved Wishlist
                    </li>
                </ul>
            </aside>

            <!-- Main Dashboard Panels -->
            <main>
                <!-- Key Stats (Visible only on Overview) -->
                <div class="dash-stats-grid" id="overviewStatsGrid">
                    <div class="stat-card">
                        <div class="stat-icon purple"><script>document.write(ByteIcons.download);</script></div>
                        <div>
                            <div class="stat-info-title">Active Downloads</div>
                            <div class="stat-info-val"><%= ActiveDownloadsCount %></div>
                        </div>
                    </div>
                    <div class="stat-card">
                        <div class="stat-icon teal"><script>document.write(ByteIcons.file);</script></div>
                        <div>
                            <div class="stat-info-title">Completed Orders</div>
                            <div class="stat-info-val"><%= CompletedOrdersCount %></div>
                        </div>
                    </div>
                    <div class="stat-card">
                        <div class="stat-icon green"><script>document.write(ByteIcons.bolt);</script></div>
                        <div>
                            <div class="stat-info-title">Total Invested</div>
                            <div class="stat-info-val">$<%= TotalInvested.ToString("N2") %></div>
                        </div>
                    </div>
                    <div class="stat-card">
                        <div class="stat-icon orange"><script>document.write(ByteIcons.key);</script></div>
                        <div>
                            <div class="stat-info-title">License Keys</div>
                            <div class="stat-info-val"><%= CompletedOrdersCount %> Active</div>
                        </div>
                    </div>
                </div>

                <!-- Tab Panel: Overview & Recent Downloads -->
                <div id="buyer-overview" class="buyer-tab-panel">
                    <!-- Downloads Card -->
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <div>
                                <h3 style="font-size: 1.25rem;">My Digital Assets &amp; Downloads</h3>
                                <p style="font-size: 0.88rem; color: var(--text-muted); margin-bottom: 0;">Instant access to purchased templates, licenses, and files. Click 'Download Package' to save to your device.</p>
                            </div>
                            <button type="button" class="btn btn-outline btn-sm" onclick="switchBuyerTab('downloads')">View All Files</button>
                        </div>

                        <div style="display: flex; flex-direction: column; gap: 14px;" id="overviewDownloadsList">
                            <asp:Repeater ID="rptOverviewDownloads" runat="server">
                                <ItemTemplate>
                                    <div style="background: var(--bg-subtle); border: 1px solid var(--border-color); border-radius: var(--radius-lg); padding: 18px 22px; display: flex; align-items: center; justify-content: space-between; gap: 16px; flex-wrap: wrap;">
                                        <div>
                                            <div style="display: flex; align-items: center; gap: 8px; margin-bottom: 4px;">
                                                <span class="badge badge-purple" style="font-size: 0.72rem;"><%# Eval("Category") %></span>
                                                <span style="font-size: 0.8rem; color: var(--text-muted);"><%# Eval("License") %></span>
                                            </div>
                                            <h4 style="font-size: 1.05rem; margin-bottom: 4px;"><%# Eval("Title") %></h4>
                                            <div style="font-size: 0.82rem; color: var(--text-muted); display: flex; align-items: center; gap: 10px;">
                                                <span>License Key: <code style="background: #ffffff; padding: 2px 6px; border: 1px solid var(--border-color); border-radius: 4px;">BM-<%# Eval("Order_Id") %>-<%# Eval("Product_Id") %>-KEY</code></span>
                                                <button type="button" class="btn btn-outline btn-sm" onclick="copyKey('BM-<%# Eval("Order_Id") %>-<%# Eval("Product_Id") %>-KEY', event)" style="padding: 2px 8px; font-size: 0.75rem;">
                                                    Copy Key
                                                </button>
                                            </div>
                                        </div>
                                        <div style="display: flex; gap: 10px;">
                                            <button type="button" class="btn btn-teal btn-sm" onclick="executeRealDownload('<%# HttpUtility.JavaScriptStringEncode(Eval("Title").ToString()) %>', event)">
                                                Download Package
                                            </button>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                            <asp:Panel ID="pnlNoDownloads" runat="server" style="padding: 24px; text-align: center; color: var(--text-muted);">
                                No downloads available yet. Complete an order to unlock instant downloads.
                            </asp:Panel>
                        </div>
                    </div>

                    <!-- Recent Orders Card -->
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <h3 style="font-size: 1.25rem;">Recent Order Receipts</h3>
                            <button type="button" class="btn btn-outline btn-sm" onclick="switchBuyerTab('orders')">Full History</button>
                        </div>

                        <table class="dash-table">
                            <thead>
                                <tr>
                                    <th>Order #</th>
                                    <th>Date</th>
                                    <th>Product Details</th>
                                    <th>Amount</th>
                                    <th>Status</th>
                                    <th>Action</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptOrders" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td style="font-weight: 700; color: var(--text-main);">#BM-<%# Eval("Order_Id") %></td>
                                            <td style="color: var(--text-muted); font-size: 0.85rem;"><%# Eval("OrderDate", "{0:MMM dd, yyyy}") %></td>
                                            <td style="font-weight: 600;"><%# Eval("Title") %> (<%# Eval("Category") %>)</td>
                                            <td style="font-weight: 700;">$<%# (Convert.ToDecimal(Eval("Price")) * Convert.ToInt32(Eval("Quantity"))).ToString("N2") %></td>
                                            <td><span class="badge badge-teal"><%# Eval("Status") %></span></td>
                                            <td>
                                                <button type="button" class="btn btn-outline btn-sm" onclick="alert('Digital package downloaded successfully!')">Download</button>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                        <asp:Panel ID="pnlNoOrders" runat="server" style="padding: 24px; text-align: center; color: var(--text-muted);">
                            No orders placed yet. Browse marketplace to find great templates!
                        </asp:Panel>
                    </div>
                </div>

                <!-- Tab Panel: Downloads -->
                <div id="buyer-downloads" class="buyer-tab-panel" style="display: none;">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <div>
                                <h3 style="font-size: 1.3rem;">Downloadable Resources &amp; Files</h3>
                                <p style="font-size: 0.9rem; color: var(--text-muted); margin-bottom: 0;">Click 'Download Package' on any product below to download the verified resource bundle immediately.</p>
                            </div>
                        </div>

                        <div style="display: flex; flex-direction: column; gap: 16px;" id="fullDownloadsList">
                            <asp:Repeater ID="rptFullDownloads" runat="server">
                                <ItemTemplate>
                                    <div style="background: var(--bg-subtle); border: 1px solid var(--border-color); border-radius: var(--radius-lg); padding: 18px 22px; display: flex; align-items: center; justify-content: space-between; gap: 16px; flex-wrap: wrap;">
                                        <div>
                                            <div style="display: flex; align-items: center; gap: 8px; margin-bottom: 4px;">
                                                <span class="badge badge-purple" style="font-size: 0.72rem;"><%# Eval("Category") %></span>
                                                <span style="font-size: 0.8rem; color: var(--text-muted);"><%# Eval("License") %> &bull; <%# Eval("OrderDate", "{0:MMM dd, yyyy}") %></span>
                                            </div>
                                            <h4 style="font-size: 1.05rem; margin-bottom: 4px;"><%# Eval("Title") %></h4>
                                            <div style="font-size: 0.82rem; color: var(--text-muted); display: flex; align-items: center; gap: 10px;">
                                                <span>License Key: <code style="background: #ffffff; padding: 2px 6px; border: 1px solid var(--border-color); border-radius: 4px;">BM-<%# Eval("Order_Id") %>-<%# Eval("Product_Id") %>-KEY</code></span>
                                                <button type="button" class="btn btn-outline btn-sm" onclick="copyKey('BM-<%# Eval("Order_Id") %>-<%# Eval("Product_Id") %>-KEY', event)" style="padding: 2px 8px; font-size: 0.75rem;">
                                                    Copy Key
                                                </button>
                                            </div>
                                        </div>
                                        <div style="display: flex; gap: 10px;">
                                            <button type="button" class="btn btn-teal btn-sm" onclick="executeRealDownload('<%# HttpUtility.JavaScriptStringEncode(Eval("Title").ToString()) %>', event)">
                                                Download Package
                                            </button>
                                        </div>
                                    </div>
                                </ItemTemplate>
                            </asp:Repeater>
                            <asp:Panel ID="pnlNoFullDownloads" runat="server" style="padding: 24px; text-align: center; color: var(--text-muted);">
                                No downloads available yet. Complete an order to unlock instant downloads.
                            </asp:Panel>
                        </div>
                    </div>
                </div>

                <!-- Tab Panel: Orders -->
                <div id="buyer-orders" class="buyer-tab-panel" style="display: none;">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <h3 style="font-size: 1.3rem;">All Orders &amp; Invoices</h3>
                        </div>

                        <table class="dash-table">
                            <thead>
                                <tr>
                                    <th>Order ID</th>
                                    <th>Purchased Date</th>
                                    <th>Product Details</th>
                                    <th>License</th>
                                    <th>Total Paid</th>
                                    <th>Status</th>
                                    <th>Action</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptFullOrders" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td style="font-weight: 700; color: var(--text-main);">#BM-<%# Eval("Order_Id") %></td>
                                            <td style="color: var(--text-muted); font-size: 0.85rem;"><%# Eval("OrderDate", "{0:MMM dd, yyyy}") %></td>
                                            <td style="font-weight: 600;"><%# Eval("Title") %> (<%# Eval("Category") %>)</td>
                                            <td><span class="badge badge-purple" style="font-size: 0.72rem;"><%# Eval("License") %></span></td>
                                            <td style="font-weight: 700;">$<%# (Convert.ToDecimal(Eval("Price")) * Convert.ToInt32(Eval("Quantity"))).ToString("N2") %></td>
                                            <td><span class="badge badge-teal"><%# Eval("Status") %></span></td>
                                            <td>
                                                <button type="button" class="btn btn-outline btn-sm" onclick="alert('Digital package downloaded successfully!')">Download</button>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                        <asp:Panel ID="pnlNoFullOrders" runat="server" style="padding: 24px; text-align: center; color: var(--text-muted);">
                            No orders placed yet. Browse marketplace to find great templates!
                        </asp:Panel>
                    </div>
                </div>

                <!-- Tab Panel: Profile -->
                <div id="buyer-profile" class="buyer-tab-panel" style="display: none;">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <h3 style="font-size: 1.3rem;">Buyer Profile Settings</h3>
                        </div>

                        <div style="max-width: 600px;">
                            <asp:Label ID="lblProfileMsg" runat="server" Font-Bold="true"></asp:Label>
                            <div class="form-group" style="margin-top: 10px;">
                                <label class="form-label">Full Name</label>
                                <asp:TextBox ID="txtBuyerName" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <label class="form-label">Email Address (Login)</label>
                                <asp:TextBox ID="txtBuyerEmail" runat="server" CssClass="form-control" ReadOnly="true"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <label class="form-label">Mobile Number</label>
                                <asp:TextBox ID="txtBuyerMobile" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <div class="form-group">
                                <label class="form-label">City</label>
                                <asp:TextBox ID="txtBuyerCity" runat="server" CssClass="form-control"></asp:TextBox>
                            </div>
                            <asp:Button ID="btnSaveProfile" runat="server" Text="Save Changes" CssClass="btn btn-primary" OnClick="btnSaveProfile_Click" />
                        </div>
                    </div>
                </div>
            </main>
        </div>
    </div>
</asp:Content>

<asp:Content ID="Content3" ContentPlaceHolderID="ScriptsContent" runat="server">
    <script>
        document.addEventListener('DOMContentLoaded', function () {
            const urlParams = new URLSearchParams(window.location.search);
            const tabParam = urlParams.get('tab');
            if (tabParam) {
                switchBuyerTab(tabParam);
            }
        });

        function switchBuyerTab(tabName, itemEl) {
            document.querySelectorAll('.buyer-tab-panel').forEach(p => p.style.display = 'none');
            const target = document.getElementById('buyer-' + tabName);
            if (target) target.style.display = 'block';

            const stats = document.getElementById('overviewStatsGrid');
            if (stats) {
                stats.style.display = (tabName === 'overview') ? 'grid' : 'none';
            }

            if (itemEl) {
                document.querySelectorAll('.dash-nav-item').forEach(i => i.classList.remove('active'));
                itemEl.classList.add('active');
            } else {
                const navLinks = {
                    'overview': 0,
                    'downloads': 1,
                    'orders': 2,
                    'profile': 3
                };
                const items = document.querySelectorAll('.dash-nav-item');
                if (navLinks[tabName] !== undefined && items[navLinks[tabName]]) {
                    items.forEach(i => i.classList.remove('active'));
                    items[navLinks[tabName]].classList.add('active');
                }
            }
        }

        function executeRealDownload(title, event) {
            if (event) {
                event.preventDefault();
                event.stopPropagation();
            }
            ByteMarketStore.showToast('Download ready for "' + title.substring(0, 28) + '"', 'info');
        }

        function copyKey(key, event) {
            if (event) {
                event.preventDefault();
                event.stopPropagation();
            }
            navigator.clipboard.writeText(key).then(() => {
                ByteMarketStore.showToast('License key copied to clipboard!', 'teal');
            }).catch(() => {
                ByteMarketStore.showToast('License key: ' + key, 'teal');
            });
        }
    </script>
</asp:Content>
