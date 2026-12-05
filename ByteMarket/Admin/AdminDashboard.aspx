<%@ Page Title="Admin Dashboard" Language="C#" MasterPageFile="~/Site.Master" AutoEventWireup="true" CodeBehind="AdminDashboard.aspx.cs" Inherits="ByteMarket.AdminDashboard" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
</asp:Content>

<asp:Content ID="Content2" ContentPlaceHolderID="MainContent" runat="server">
    <!-- Header -->
    <div class="dash-hero dash-hero-admin">
        <div class="container">
            <div style="display: flex; align-items: center; justify-content: space-between; flex-wrap: wrap; gap: 16px;">
                <div>
                    <div style="font-size: 0.88rem; color: #fca5a5; font-weight: 600; margin-bottom: 4px;">System Administration</div>
                    <h1 style="font-size: 2.2rem; margin-bottom: 0; color: #ffffff;">Admin Management Portal</h1>
                </div>
                <div style="display: flex; gap: 10px; align-items: center;">
                    <span class="badge badge-danger" style="font-size: 0.85rem; padding: 6px 14px;">Platform Health: 100% Operational</span>
                    <button type="button" class="btn btn-primary btn-sm" onclick="switchAdminTab('add-product')">+ Add New Product</button>
                    <a href='<%= ResolveUrl("~/Default.aspx") %>' class="btn btn-white btn-sm">Visit Public Store</a>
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
                    <div class="dash-avatar-lg" style="background: linear-gradient(135deg, var(--danger), #1e293b);">AD</div>
                    <div>
                        <div style="font-weight: 800; color: var(--text-main); font-size: 1.1rem;"><%= Session["user"] != null ? Session["user"].ToString() : "Admin" %></div>
                        <div style="font-size: 0.82rem; color: var(--text-muted);"><%= Session["email"] != null ? Session["email"].ToString() : "admin@bytemarket.io" %></div>
                        <span class="badge badge-danger" style="margin-top: 6px;">Super Admin</span>
                    </div>
                </div>

                <ul class="dash-nav-links">
                    <li class="dash-nav-item active" onclick="switchAdminTab('overview', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.template);</script></span>
                        <span>System Overview</span>
                    </li>
                    <li class="dash-nav-item" onclick="switchAdminTab('products', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.cube);</script></span>
                        <span>Product Approvals (<strong style="color: var(--warning);"><%= PendingApprovalsCount %></strong>)</span>
                    </li>
                    <li class="dash-nav-item" onclick="switchAdminTab('add-product', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.plus);</script></span>
                        <span>Add New Product</span>
                    </li>
                    <li class="dash-nav-item" onclick="switchAdminTab('categories', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.folder);</script></span>
                        <span>Categories</span>
                    </li>
                    <li class="dash-nav-item" onclick="switchAdminTab('users', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.sparkles);</script></span>
                        <span>User Accounts (<%= RegisteredUsersCount %>)</span>
                    </li>
                    <li class="dash-nav-item" onclick="switchAdminTab('orders', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.file);</script></span>
                        <span>Global Orders Log</span>
                    </li>
                    <li class="dash-nav-item" onclick="switchAdminTab('coupons', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.key);</script></span>
                        <span>Promo Codes</span>
                    </li>
                    <li class="dash-nav-item" onclick="switchAdminTab('payouts', this)">
                        <span style="display: inline-flex; align-items: center;"><script>document.write(ByteIcons.bolt);</script></span>
                        <span>Seller Payouts</span>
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

                <!-- Tab 2: Product Approvals & Moderation -->
                <div id="admin-products" class="admin-tab-panel" style="display: none;">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <div>
                                <h3 style="font-size: 1.3rem;">Product Catalog Moderation</h3>
                                <p style="font-size: 0.9rem; color: var(--text-muted); margin-bottom: 0;">Approve or reject seller product submissions before they appear in the marketplace.</p>
                            </div>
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
                                <asp:Repeater ID="rptApprovalQueue" runat="server" OnItemCommand="rptModeration_ItemCommand">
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
                                                <asp:LinkButton ID="btnApproveTab" runat="server" CommandName="Approve" CommandArgument='<%# Eval("Product_Id") %>' CssClass="btn btn-teal btn-sm" Visible='<%# Eval("Status").ToString() != "Approved" %>'>Approve</asp:LinkButton>
                                                <asp:LinkButton ID="btnRejectTab" runat="server" CommandName="Reject" CommandArgument='<%# Eval("Product_Id") %>' CssClass="btn btn-outline btn-sm" Visible='<%# Eval("Status").ToString() != "Rejected" %>'>Reject</asp:LinkButton>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </div>

                <!-- Tab 2b: Add New Product (Admin) -->
                <div id="admin-add-product" class="admin-tab-panel" style="display: none;">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <div>
                                <h3 style="font-size: 1.3rem;">Add New Digital Product</h3>
                                <p style="font-size: 0.9rem; color: var(--text-muted); margin-bottom: 0;">Publish a new digital product directly to the ByteMarket catalog.</p>
                            </div>
                        </div>

                        <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 20px;">
                            <div class="form-group" style="grid-column: 1 / -1;">
                                <label class="form-label">Product Title *</label>
                                <asp:TextBox ID="txtAdminProdTitle" runat="server" CssClass="form-control" placeholder="e.g. HyperFlow - SaaS Dashboard UI Kit"></asp:TextBox>
                            </div>

                            <div class="form-group">
                                <label class="form-label">Category *</label>
                                <asp:DropDownList ID="ddlAdminCategory" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="UI Kits">UI Kits &amp; Design</asp:ListItem>
                                    <asp:ListItem Value="Website Templates">Website Templates</asp:ListItem>
                                    <asp:ListItem Value="Icons">Icon Packs</asp:ListItem>
                                    <asp:ListItem Value="3D Graphics">3D &amp; Graphics</asp:ListItem>
                                    <asp:ListItem Value="CMS & Themes">CMS &amp; Themes</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="form-group">
                                <label class="form-label">Selling Price (USD $) *</label>
                                <asp:TextBox ID="txtAdminProdPrice" runat="server" CssClass="form-control" Text="29.00"></asp:TextBox>
                            </div>

                            <div class="form-group">
                                <label class="form-label">Initial Status</label>
                                <asp:DropDownList ID="ddlAdminProdStatus" runat="server" CssClass="form-control">
                                    <asp:ListItem Value="Approved">Approved (Live Now)</asp:ListItem>
                                    <asp:ListItem Value="Pending">Pending Review</asp:ListItem>
                                </asp:DropDownList>
                            </div>

                            <div class="form-group" style="grid-column: 1 / -1;">
                                <label class="form-label">Product Description</label>
                                <asp:TextBox ID="txtAdminProdDesc" runat="server" TextMode="MultiLine" Rows="4" CssClass="form-control" placeholder="Describe the features and files included..."></asp:TextBox>
                            </div>
                        </div>

                        <div style="margin-top: 24px; padding-top: 20px; border-top: 1px solid var(--border-color); display: flex; justify-content: flex-end; gap: 12px;">
                            <button type="button" class="btn btn-secondary" onclick="switchAdminTab('products')">Cancel</button>
                            <asp:Button ID="btnAdminAddProduct" runat="server" Text="Publish Product" CssClass="btn btn-primary btn-lg" OnClick="btnAdminAddProduct_Click" />
                        </div>
                    </div>
                </div>

                <!-- Tab 3: Category Management -->
                <div id="admin-categories" class="admin-tab-panel" style="display: none;">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <div>
                                <h3 style="font-size: 1.3rem;">Dynamic Categories Management</h3>
                                <p style="font-size: 0.9rem; color: var(--text-muted); margin-bottom: 0;">Add or remove marketplace categories used by admins and sellers.</p>
                            </div>
                        </div>

                        <div style="display: flex; gap: 12px; align-items: flex-end; margin-bottom: 24px; flex-wrap: wrap;">
                            <div class="form-group" style="flex: 1; min-width: 240px; margin-bottom: 0;">
                                <label class="form-label">New Category Name</label>
                                <asp:TextBox ID="txtNewCategory" runat="server" CssClass="form-control" placeholder="e.g. Audio &amp; Sound FX"></asp:TextBox>
                            </div>
                            <asp:Button ID="btnAddCategory" runat="server" Text="+ Add Category" CssClass="btn btn-primary" OnClick="btnAddCategory_Click" />
                        </div>

                        <table class="dash-table">
                            <thead>
                                <tr>
                                    <th>Category Name</th>
                                    <th>Total Products</th>
                                    <th>Total Catalog Value</th>
                                    <th>Action</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptCategories" runat="server" OnItemCommand="rptCategories_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td style="font-weight: 700; color: var(--text-main);"><%# Eval("CategoryName") %></td>
                                            <td><%# Eval("TotalProducts") %> Products</td>
                                            <td style="font-weight: 700; color: var(--accent-teal);">$<%# Eval("TotalValue", "{0:N2}") %></td>
                                            <td>
                                                <asp:LinkButton ID="btnDeleteCat" runat="server" CommandName="DeleteCategory" CommandArgument='<%# Eval("Category_Id") %>' CssClass="remove-btn" OnClientClick="return confirm('Delete this category?');" style="color: var(--danger); text-decoration: none;">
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

                <!-- Tab 6: Promo Codes / Discounts -->
                <div id="admin-coupons" class="admin-tab-panel" style="display: none;">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <div>
                                <h3 style="font-size: 1.3rem;">Promo Codes &amp; Discounts</h3>
                                <p style="font-size: 0.9rem; color: var(--text-muted); margin-bottom: 0;">Create and manage discount codes applied at checkout.</p>
                            </div>
                        </div>

                        <div style="display: grid; grid-template-columns: 1.5fr 1fr 1fr auto; gap: 14px; align-items: flex-end; margin-bottom: 24px;">
                            <div class="form-group" style="margin-bottom: 0;">
                                <label class="form-label">Promo Code</label>
                                <asp:TextBox ID="txtCouponCode" runat="server" CssClass="form-control" placeholder="e.g. SAVE20"></asp:TextBox>
                            </div>
                            <div class="form-group" style="margin-bottom: 0;">
                                <label class="form-label">Discount (%)</label>
                                <asp:TextBox ID="txtDiscountPercent" runat="server" CssClass="form-control" Text="20"></asp:TextBox>
                            </div>
                            <div class="form-group" style="margin-bottom: 0;">
                                <label class="form-label">Expiry Date (Optional)</label>
                                <asp:TextBox ID="txtCouponExpiry" runat="server" TextMode="Date" CssClass="form-control"></asp:TextBox>
                            </div>
                            <asp:Button ID="btnAddCoupon" runat="server" Text="+ Create Code" CssClass="btn btn-primary" OnClick="btnAddCoupon_Click" />
                        </div>

                        <table class="dash-table">
                            <thead>
                                <tr>
                                    <th>Code</th>
                                    <th>Discount</th>
                                    <th>Expiry Date</th>
                                    <th>Status</th>
                                    <th>Actions</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptCoupons" runat="server" OnItemCommand="rptCoupons_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td style="font-weight: 800; color: var(--primary);"><%# Eval("Code") %></td>
                                            <td style="font-weight: 700;"><%# Eval("DiscountPercent") %>% OFF</td>
                                            <td style="color: var(--text-muted); font-size: 0.85rem;">
                                                <%# Eval("ExpiryDate") == DBNull.Value ? "No Expiry" : Convert.ToDateTime(Eval("ExpiryDate")).ToString("MMM dd, yyyy") %>
                                            </td>
                                            <td>
                                                <span class='<%# Convert.ToBoolean(Eval("IsActive")) ? "badge badge-teal" : "badge badge-danger" %>'>
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Active" : "Disabled" %>
                                                </span>
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="btnToggleCoupon" runat="server" CommandName="ToggleCoupon" CommandArgument='<%# Eval("Coupon_Id") %>' CssClass="btn btn-outline btn-sm">
                                                    <%# Convert.ToBoolean(Eval("IsActive")) ? "Disable" : "Enable" %>
                                                </asp:LinkButton>
                                                <asp:LinkButton ID="btnDeleteCoupon" runat="server" CommandName="DeleteCoupon" CommandArgument='<%# Eval("Coupon_Id") %>' CssClass="btn btn-outline btn-sm" OnClientClick="return confirm('Delete this promo code?');" style="color: var(--danger);">
                                                    Delete
                                                </asp:LinkButton>
                                            </td>
                                        </tr>
                                    </ItemTemplate>
                                </asp:Repeater>
                            </tbody>
                        </table>
                    </div>
                </div>

                <!-- Tab 7: Seller Payouts Management -->
                <div id="admin-payouts" class="admin-tab-panel" style="display: none;">
                    <div class="dash-card">
                        <div class="dash-card-header">
                            <div>
                                <h3 style="font-size: 1.3rem;">Seller Payouts Management</h3>
                                <p style="font-size: 0.9rem; color: var(--text-muted); margin-bottom: 0;">Review and approve creator withdrawal requests.</p>
                            </div>
                        </div>

                        <table class="dash-table">
                            <thead>
                                <tr>
                                    <th>Payout #</th>
                                    <th>Seller</th>
                                    <th>Amount</th>
                                    <th>Requested On</th>
                                    <th>Status</th>
                                    <th>Action</th>
                                </tr>
                            </thead>
                            <tbody>
                                <asp:Repeater ID="rptAdminPayouts" runat="server" OnItemCommand="rptAdminPayouts_ItemCommand">
                                    <ItemTemplate>
                                        <tr>
                                            <td style="font-weight: 700;">#PAY-<%# Eval("Payout_Id") %></td>
                                            <td>
                                                <div style="font-weight: 600;"><%# Eval("SellerName") %></div>
                                                <div style="font-size: 0.8rem; color: var(--text-muted);"><%# Eval("Email") %></div>
                                            </td>
                                            <td style="font-weight: 800; color: var(--accent-teal);">$<%# Eval("Amount", "{0:N2}") %></td>
                                            <td style="color: var(--text-muted); font-size: 0.85rem;"><%# Eval("RequestedAt", "{0:MMM dd, yyyy}") %></td>
                                            <td>
                                                <span class='<%# Eval("Status").ToString() == "Paid" ? "badge badge-teal" : (Eval("Status").ToString() == "Pending" ? "badge badge-purple" : "badge badge-danger") %>'>
                                                    <%# Eval("Status") %>
                                                </span>
                                            </td>
                                            <td>
                                                <asp:LinkButton ID="btnPayPayout" runat="server" CommandName="PayPayout" CommandArgument='<%# Eval("Payout_Id") %>' CssClass="btn btn-teal btn-sm" Visible='<%# Eval("Status").ToString() == "Pending" %>'>Mark Paid</asp:LinkButton>
                                                <asp:LinkButton ID="btnRejectPayout" runat="server" CommandName="RejectPayout" CommandArgument='<%# Eval("Payout_Id") %>' CssClass="btn btn-outline btn-sm" Visible='<%# Eval("Status").ToString() == "Pending" %>'>Reject</asp:LinkButton>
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
            } else {
                const navMap = {
                    'overview': 0,
                    'products': 1,
                    'add-product': 2,
                    'categories': 3,
                    'users': 4,
                    'orders': 5,
                    'coupons': 6,
                    'payouts': 7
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
                switchAdminTab(tabParam);
            }
        });
    </script>
</asp:Content>
