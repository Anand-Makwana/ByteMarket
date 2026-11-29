<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="ByteMarket.AdminDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header -->
    <div style="background-color: var(--bg-subtle); border-bottom: 1px solid var(--border-color); padding: 32px 0;">
        <div class="container">
            <div style="display: flex; align-items: center; justify-content: space-between; flex-wrap: wrap; gap: 16px;">
                <div>
                    <div style="font-size: 0.88rem; color: var(--text-muted); margin-bottom: 4px;">System Administration</div>
                    <h1 style="font-size: 2.2rem; margin-bottom: 0;">Admin Management Portal</h1>
                </div>
                <div style="display: flex; gap: 10px;">
                    <span class="badge badge-purple" style="font-size: 0.85rem; padding: 6px 14px;">Platform Health: 100% Operational</span>
                    <a href='<%= ResolveUrl("~/Default.aspx") %>' class="btn btn-outline btn-sm">Visit Public Store</a>
                </div>
            </div>
        </div>
    </div>

    <div class="container section-py-sm">
        <asp:Label ID="lblAdminMsg" runat="server" Font-Bold="true" style="margin-bottom: 16px; display: block;"></asp:Label>

        <div class="dashboard-layout">
            <!-- Left Sidebar Navigation -->
            <aside class="dashboard-nav-card">
                <div class="dash-user-header">
                    <div class="dash-avatar-lg" style="background: linear-gradient(135deg, var(--danger), var(--primary));">AD</div>
                    <div>
                        <div style="font-weight: 800; color: var(--text-main); font-size: 1.1rem;"><%= Session["user"] != null ? Session["user"].ToString() : "Admin" %></div>
                        <div style="font-size: 0.82rem; color: var(--text-muted);"><%= Session["email"] != null ? Session["email"].ToString() : "admin@bytemarket.io" %></div>
                        <span class="badge badge-danger" style="margin-top: 6px;">Super Admin</span>
                    </div>
                </div>

                <ul class="dash-nav-links">
                    <li class="dash-nav-item active" onclick="switchAdminTab('overview', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.template);</script></span> System Overview
                    </li>
                    <li class="dash-nav-item" onclick="switchAdminTab('products', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.cube);</script></span> Product Approvals (<span style="color: var(--warning); font-weight: bold;"><%= PendingApprovalsCount %></span>)
                    </li>
                    <li class="dash-nav-item" onclick="switchAdminTab('categories', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.folder);</script></span> Categories
                    </li>
                    <li class="dash-nav-item" onclick="switchAdminTab('users', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.sparkles);</script></span> User Accounts (<%= RegisteredUsersCount %>)
                    </li>
                    <li class="dash-nav-item" onclick="switchAdminTab('orders', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.file);</script></span> Global Orders Log
                    </li>
                </ul>
            </aside>

            <!-- Main Admin Panels -->
            <main>
                <!-- Platform Metrics (Visible on Overview) -->
                <div class="dash-stats-grid" id="adminStatsGrid">
                    <div class="stat-card">
                        <div class="stat-icon green"><script>document.write(ByteIcons.bolt);</script></div>
                        <div>
                            <div class="stat-info-title">Platform GMV (Total)</div>
                            <div class="stat-info-val">$<%= TotalGMV.ToString("N2") %></div>
                        </div>
                    </div>
                    <div class="stat-card">
                        <div class="stat-icon purple"><script>document.write(ByteIcons.bolt);</script></div>
                        <div>
                            <div class="stat-info-title">Platform Fee (15%)</div>
                            <div class="stat-info-val">$<%= PlatformFee.ToString("N2") %></div>
                        </div>
                    </div>
                    <div class="stat-card">
                        <div class="stat-icon teal"><script>document.write(ByteIcons.sparkles);</script></div>
                        <div>
                            <div class="stat-info-title">Registered Accounts</div>
                            <div class="stat-info-val"><%= RegisteredUsersCount %></div>
                        </div>
                    </div>
                    <div class="stat-card">
                        <div class="stat-icon orange"><script>document.write(ByteIcons.cube);</script></div>
                        <div>
                            <div class="stat-info-title">Live Products</div>
                            <div class="stat-info-val"><%= LiveProductsCount %></div>
                        </div>
                    </div>
                </div>

                <!-- Tab 1: Overview -->
                <div id="admin-overview" class="admin-tab-panel">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <h3 style="font-size: 1.25rem;">Live Product Catalog &amp; Moderation</h3>
                            <button type="button" class="btn btn-outline btn-sm" onclick="switchAdminTab('products')">View Queue</button>
                        </div>
                        <table class="dash-table">
                            <thead>
                                <tr>
                                    <th>ID</th>
                                    <th>Product Title</th>
                                    <th>Category</th>
                                    <th>Price</th>
                                    <th>Status</th>
                                    <th>Action</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptModeration" runat="server" OnItemCommand="rptModeration_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td>#<%# Eval("Product_Id") %></td>
                                            <td style="font-weight: 600;"><%# Eval("Title") %></td>
                                            <td><%# Eval("Category") %></td>
                                            <td style="font-weight: 700;">$<%# Eval("Price", "{0:N2}") %></td>
                                            <td>
                                                <span class='<%# Eval("Status").ToString() == "Approved" ? "badge badge-teal" : (Eval("Status").ToString() == "Pending" ? "badge badge-purple" : "badge badge-danger") %>'>
                                                    <%# Eval("Status") %>
                                                </span>
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="btnApprove" runat="server" CommandName="Approve" CommandArgument='<%# Eval("Product_Id") %>' CssClass="btn btn-teal btn-sm" Visible='<%# Eval("Status").ToString() != "Approved" %>'>Approve</asp:LinkButton>
                                                <asp:LinkButton ID="btnReject" runat="server" CommandName="Reject" CommandArgument='<%# Eval("Product_Id") %>' CssClass="btn btn-outline btn-sm" Visible='<%# Eval("Status").ToString() != "Rejected" %>'>Reject</asp:LinkButton>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </div>

                <!-- Tab 2: Product Approvals & Moderation (Separate view) -->
                <div id="admin-products" class="admin-tab-panel" style="display: none;">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <div>
                                <h3 style="font-size: 1.3rem;">Product Catalog Moderation</h3>
                                <p style="font-size: 0.9rem; color: var(--text-muted); margin-bottom: 0;">Approve or reject community product submissions before they hit the marketplace.</p>
                            </div>
                        </div>

                        <p style="color: var(--text-muted); padding: 10px 0;">Use the actions above in the system overview table to moderate products.</p>
                    </div>
                </div>

                <!-- Tab 3: Category Management -->
                <div id="admin-categories" class="admin-tab-panel" style="display: none;">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <div>
                                <h3 style="font-size: 1.3rem;">Marketplace Categories Breakdown</h3>
                                <p style="font-size: 0.9rem; color: var(--text-muted); margin-bottom: 0;">Real-time product inventory distribution across categories.</p>
                            </div>
                        </div>

                        <table class="dash-table">
                            <thead>
                                <tr>
                                    <th>Category Name</th>
                                    <th>Total Products In Catalog</th>
                                    <th>Total Catalog Value</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptCategories" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td style="font-weight: 700; color: var(--text-main);"><%# Eval("Category") %></td>
                                            <td><%# Eval("TotalProducts") %> Products</td>
                                            <td style="font-weight: 700; color: var(--accent-teal);">$<%# Eval("TotalValue", "{0:N2}") %></td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </div>

                <!-- Tab 4: User Accounts -->
                <div id="admin-users" class="admin-tab-panel" style="display: none;">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <h3 style="font-size: 1.3rem;">Registered User Accounts</h3>
                        </div>

                        <table class="dash-table">
                            <thead>
                                <tr>
                                    <th>ID</th>
                                    <th>Full Name</th>
                                    <th>Email (Login)</th>
                                    <th>Role</th>
                                    <th>City</th>
                                    <th>Mobile</th>
                                    <th>Action</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptUsers" runat="server" OnItemCommand="rptUsers_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td style="font-weight: 700;">#<%# Eval("User_Id") %></td>
                                            <td style="font-weight: 600;"><%# Eval("FullName") %></td>
                                            <td style="color: var(--text-muted); font-size: 0.88rem;"><%# Eval("Email") %></td>
                                            <td>
                                                <span class='<%# Eval("Role").ToString() == "Admin" ? "badge badge-danger" : (Eval("Role").ToString() == "Seller" ? "badge badge-purple" : "badge badge-teal") %>'>
                                                    <%# Eval("Role") %>
                                                </span>
                                            </td>
                                            <td><%# Eval("City") %></td>
                                            <td><%# Eval("Mobile") %></td>
                                            <td>
                                                <asp:LinkButton ID="btnDelUser" runat="server" CommandName="DeleteUser" CommandArgument='<%# Eval("User_Id") %>' CssClass="remove-btn" ToolTip="Delete Account" OnClientClick="return confirm('Are you sure you want to delete this user?');" style="color: var(--danger); font-size: 1rem; text-decoration: none;">
                                                    &#10005; Remove
                                                </asp:LinkButton>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </div>

                <!-- Tab 5: Platform Orders Log -->
                <div id="admin-orders" class="admin-tab-panel" style="display: none;">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <h3 style="font-size: 1.3rem;">All Platform Orders Log</h3>
                        </div>

                        <table class="dash-table">
                            <thead>
                                <tr>
                                    <th>Order #</th>
                                    <th>Buyer Name</th>
                                    <th>Product Purchased</th>
                                    <th>Date</th>
                                    <th>Gross Amount</th>
                                    <th>Platform Fee (15%)</th>
                                    <th>Status</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptAdminOrders" runat="server">
                                    <ItemTemplate>
                                        <tr>
                                            <td style="font-weight: 700; color: var(--text-main);">#BM-<%# Eval("Order_Id") %></td>
                                            <td style="font-weight: 600;"><%# Eval("BuyerName") %></td>
                                            <td><%# Eval("Title") %> (<%# Eval("Category") %>)</td>
                                            <td style="color: var(--text-muted); font-size: 0.85rem;"><%# Eval("OrderDate", "{0:MMM dd, yyyy}") %></td>
                                            <td style="font-weight: 700;">$<%# Eval("TotalPrice", "{0:N2}") %></td>
                                            <td style="color: var(--accent-teal); font-weight: 600;">$<%# Eval("Fee", "{0:N2}") %></td>
                                            <td><span class="badge badge-teal"><%# Eval("Status") %></span></td>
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
        function switchAdminTab(tabName, itemEl) {
            document.querySelectorAll('.admin-tab-panel').forEach(p => p.style.display = 'none');
            const target = document.getElementById('admin-' + tabName);
            if (target) target.style.display = 'block';

            // Show Stats only on overview
            const stats = document.getElementById('adminStatsGrid');
            if (stats) {
                stats.style.display = (tabName === 'overview') ? 'grid' : 'none';
            }

            if (itemEl) {
                document.querySelectorAll('.dash-nav-item').forEach(i => i.classList.remove('active'));
                itemEl.classList.add('active');
            }
        }
    </script>
</asp:Content>
