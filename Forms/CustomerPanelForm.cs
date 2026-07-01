using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using midproject_winform.BL;
using midproject_winform.DL;

namespace midproject_winform
{
    public class CustomerPanelForm : Form
    {
        private int customerId;
        private Customer customer;
        private Panel sidebar, contentPanel;
        private Label lblPageTitle;
        private Button activeNavBtn;

        // Repos
        private CustomerRepo custRepo = new CustomerRepo();
        private RestaurantRepo restRepo = new RestaurantRepo();
        private MenuItemRepo menuRepo = new MenuItemRepo();
        private OrderRepo orderRepo = new OrderRepo();
        private DriverRepo driverRepo = new DriverRepo();
        private ComplaintRepo compRepo = new ComplaintRepo();

        public CustomerPanelForm(int customerId)
        {
            this.customerId = customerId;
            this.customer = custRepo.GetById(customerId);
            SetupUI();
            ShowDashboard();
        }

        private void SetupUI()
        {
            this.Text = "FoodExpress — Customer Panel";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = UITheme.DarkBg;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // ─── SIDEBAR ──────────────────────────────────────
            sidebar = new Panel
            {
                Size = new Size(230, 700),
                Location = new Point(0, 0),
                BackColor = UITheme.SidebarBg
            };

            // Sidebar top accent
            var sideAccent = new Panel { Size = new Size(4, 700), Location = new Point(226, 0), BackColor = UITheme.Accent };
            sidebar.Controls.Add(sideAccent);

            // Logo area
            var logoPanel = new Panel { Size = new Size(226, 80), Location = new Point(0, 0), BackColor = Color.FromArgb(20, 20, 28) };
            var lblLogo = new Label
            {
                Text = "🍔 FoodExpress",
                Font = new Font("Segoe UI", 13, FontStyle.Bold),
                ForeColor = UITheme.Accent,
                Size = new Size(220, 50),
                Location = new Point(5, 15),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            logoPanel.Controls.Add(lblLogo);

            // User info card
            var userCard = new Panel { Size = new Size(210, 70), Location = new Point(8, 88), BackColor = UITheme.CardBg };
            string initials = customer != null && customer.getname().Length > 0
                ? customer.getname().Substring(0, 1).ToUpper() : "C";
            var lblAvatar = new Label
            {
                Text = initials,
                Font = new Font("Segoe UI", 18, FontStyle.Bold),
                ForeColor = UITheme.DarkBg,
                Size = new Size(44, 44),
                Location = new Point(8, 13),
                BackColor = UITheme.Accent,
                TextAlign = ContentAlignment.MiddleCenter
            };
            var lblCustName = new Label
            {
                Text = customer?.getname() ?? "Customer",
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = UITheme.TextPrimary,
                Size = new Size(145, 22),
                Location = new Point(60, 14),
                BackColor = Color.Transparent
            };
            var lblCustRole = new Label
            {
                Text = "● Online",
                Font = new Font("Segoe UI", 8),
                ForeColor = UITheme.Success,
                Size = new Size(145, 18),
                Location = new Point(60, 36),
                BackColor = Color.Transparent
            };
            userCard.Controls.AddRange(new Control[] { lblAvatar, lblCustName, lblCustRole });

            // Nav buttons
            string[] navLabels  = { "🏠  Dashboard", "🍽  Restaurants", "📋  Menu", "🛒  Place Order", "📦  My Orders", "🧾  My Bill", "🚚  Track Delivery", "⚠  Complaint", "🚪  Logout" };
            Action[] navActions = {
                ShowDashboard, ShowRestaurants, ShowMenu,
                ShowPlaceOrder, ShowMyOrders, ShowMyBill,
                ShowTrackDelivery, ShowComplaint, DoLogout
            };

            Button[] navBtns = new Button[navLabels.Length];
            for (int i = 0; i < navLabels.Length; i++)
            {
                int idx = i;
                bool isDivider = i == navLabels.Length - 1;
                int yPos = 175 + i * 50 + (isDivider ? 12 : 0);

                var btn = new Button
                {
                    Text = navLabels[i],
                    Size = new Size(210, 44),
                    Location = new Point(8, yPos),
                    Font = UITheme.FontSidebar,
                    ForeColor = UITheme.TextSecondary,
                    BackColor = Color.Transparent,
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(12, 0, 0, 0),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 40, 55);
                btn.Click += (s, e) =>
                {
                    SetActiveNav((Button)s);
                    navActions[idx]();
                };
                navBtns[i] = btn;
                sidebar.Controls.Add(btn);
                if (idx == 0) { activeNavBtn = btn; SetActiveNav(btn); }
            }

            sidebar.Controls.AddRange(new Control[] { logoPanel, userCard });

            // ─── MAIN CONTENT AREA ───────────────────────────
            var headerBar = new Panel
            {
                Size = new Size(870, 60),
                Location = new Point(230, 0),
                BackColor = UITheme.CardBg
            };

            lblPageTitle = new Label
            {
                Text = "Dashboard",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = UITheme.TextPrimary,
                Size = new Size(600, 40),
                Location = new Point(25, 10),
                BackColor = Color.Transparent
            };

            var lblDate = new Label
            {
                Text = DateTime.Now.ToString("ddd, dd MMM yyyy"),
                Font = UITheme.FontSmall,
                ForeColor = UITheme.TextMuted,
                Size = new Size(200, 40),
                Location = new Point(640, 10),
                TextAlign = ContentAlignment.MiddleRight,
                BackColor = Color.Transparent
            };

            headerBar.Controls.AddRange(new Control[] { lblPageTitle, lblDate });

            contentPanel = new Panel
            {
                Size = new Size(870, 640),
                Location = new Point(230, 60),
                BackColor = UITheme.DarkBg,
                AutoScroll = true
            };

            this.Controls.AddRange(new Control[] { sidebar, headerBar, contentPanel });
        }

        private void SetActiveNav(Button btn)
        {
            if (activeNavBtn != null)
            {
                activeNavBtn.BackColor = Color.Transparent;
                activeNavBtn.ForeColor = UITheme.TextSecondary;
            }
            btn.BackColor = Color.FromArgb(255, 140, 0, 20);
            btn.ForeColor = UITheme.Accent;
            activeNavBtn = btn;
        }

        private void ClearContent(string title)
        {
            lblPageTitle.Text = title;
            contentPanel.Controls.Clear();
        }

        // ─── DASHBOARD ───────────────────────────────────────
        private void ShowDashboard()
        {
            ClearContent("Dashboard");

            // Welcome banner
            var banner = new Panel { Size = new Size(820, 100), Location = new Point(25, 20), BackColor = UITheme.CardBg };
            var lblHi = new Label
            {
                Text = $"Welcome back, {customer?.getname() ?? "Customer"}! 👋",
                Font = new Font("Segoe UI", 17, FontStyle.Bold),
                ForeColor = UITheme.TextPrimary,
                Size = new Size(560, 36),
                Location = new Point(20, 18),
                BackColor = Color.Transparent
            };
            var lblHiSub = new Label
            {
                Text = "What would you like to order today?",
                Font = UITheme.FontBody,
                ForeColor = UITheme.TextSecondary,
                Size = new Size(400, 24),
                Location = new Point(20, 56),
                BackColor = Color.Transparent
            };
            var lblEmoji = new Label
            {
                Text = "🍕",
                Font = new Font("Segoe UI Emoji", 44),
                Size = new Size(80, 80),
                Location = new Point(720, 10),
                BackColor = Color.Transparent
            };
            banner.Controls.AddRange(new Control[] { lblHi, lblHiSub, lblEmoji });

            // Quick stat cards
            var orders = orderRepo.GetByCustomer(customerId);
            MakeStatCard("Total Orders", orders.Count.ToString(), "📦", UITheme.Info, new Point(25, 140));
            MakeStatCard("Pending", orders.FindAll(o => o.getStatus() == "Pending").Count.ToString(), "⏳", UITheme.Warning, new Point(230, 140));
            MakeStatCard("Delivered", orders.FindAll(o => o.getStatus() == "Delivered").Count.ToString(), "✅", UITheme.Success, new Point(435, 140));

            float totalSpent = 0;
            foreach (var o in orders) totalSpent += o.getTotalAmount();
            MakeStatCard("Total Spent", "Rs. " + totalSpent.ToString("N0"), "💰", UITheme.Accent, new Point(640, 140));

            // Recent orders
            var recentLbl = UITheme.CreateLabel("Recent Orders", UITheme.FontSubhead, UITheme.TextPrimary, new Size(300, 30), new Point(25, 265));
            recentLbl.BackColor = Color.Transparent;

            var dgv = CreateStyledGrid(new Size(820, 200), new Point(25, 300));
            dgv.Columns.Add("id", "Order #");
            dgv.Columns.Add("rest", "Restaurant");
            dgv.Columns.Add("items", "Items");
            dgv.Columns.Add("total", "Amount");
            dgv.Columns.Add("status", "Status");
            dgv.Columns.Add("date", "Date");
            dgv.Columns["id"].Width = 70;
            dgv.Columns["rest"].Width = 140;
            dgv.Columns["items"].Width = 200;
            dgv.Columns["total"].Width = 90;
            dgv.Columns["status"].Width = 100;
            dgv.Columns["date"].Width = 120;

            foreach (var o in orders)
            {
                int row = dgv.Rows.Add(
                    "#" + o.getOrderId(), o.getRestaurantName(), o.getItems(),
                    "Rs. " + o.getTotalAmount().ToString("N0"), o.getStatus(),
                    o.getOrderDate().ToString("dd/MM/yy HH:mm"));
                ColorStatusRow(dgv, row, o.getStatus());
            }

            contentPanel.Controls.AddRange(new Control[] { banner, recentLbl, dgv });
        }

        private void MakeStatCard(string title, string value, string icon, Color accent, Point loc)
        {
            var card = new Panel { Size = new Size(185, 80), Location = loc, BackColor = UITheme.CardBg };
            var leftBar = new Panel { Size = new Size(4, 80), Location = new Point(0, 0), BackColor = accent };
            var lIcon = new Label { Text = icon, Font = new Font("Segoe UI Emoji", 20), Size = new Size(45, 40), Location = new Point(12, 20), BackColor = Color.Transparent };
            var lVal = new Label { Text = value, Font = new Font("Segoe UI", 14, FontStyle.Bold), ForeColor = accent, Size = new Size(120, 28), Location = new Point(58, 14), BackColor = Color.Transparent };
            var lTitle = new Label { Text = title, Font = UITheme.FontSmall, ForeColor = UITheme.TextSecondary, Size = new Size(120, 18), Location = new Point(58, 44), BackColor = Color.Transparent };
            card.Controls.AddRange(new Control[] { leftBar, lIcon, lVal, lTitle });
            contentPanel.Controls.Add(card);
        }

        // ─── RESTAURANTS ──────────────────────────────────────
        private void ShowRestaurants()
        {
            ClearContent("Browse Restaurants");

            var lblSub = UITheme.CreateLabel("Choose from our partner restaurants", UITheme.FontBody, UITheme.TextSecondary,
                new Size(600, 25), new Point(25, 15));
            lblSub.BackColor = Color.Transparent;

            var restaurants = restRepo.GetAll();
            int yPos = 50; int col = 0;

            foreach (var r in restaurants)
            {
                int x = 25 + col * 280;
                var card = new Panel { Size = new Size(260, 120), Location = new Point(x, yPos), BackColor = UITheme.CardBg, Cursor = Cursors.Hand };
                var topBar = new Panel { Size = new Size(260, 4), Location = new Point(0, 0), BackColor = UITheme.Accent };
                var lblName = new Label
                {
                    Text = r.name,
                    Font = new Font("Segoe UI", 11, FontStyle.Bold),
                    ForeColor = UITheme.TextPrimary,
                    Size = new Size(240, 28),
                    Location = new Point(12, 12),
                    BackColor = Color.Transparent
                };
                var lblCuisine = new Label
                {
                    Text = "🍽 " + r.cuisine,
                    Font = UITheme.FontSmall,
                    ForeColor = UITheme.Accent,
                    Size = new Size(240, 20),
                    Location = new Point(12, 42),
                    BackColor = Color.Transparent
                };
                var lblAddr = new Label
                {
                    Text = "📍 " + r.address,
                    Font = UITheme.FontSmall,
                    ForeColor = UITheme.TextSecondary,
                    Size = new Size(240, 20),
                    Location = new Point(12, 62),
                    BackColor = Color.Transparent
                };
                var btnMenu = new Button
                {
                    Text = "View Menu →",
                    Font = UITheme.FontBtnSm,
                    ForeColor = UITheme.Accent,
                    BackColor = Color.Transparent,
                    FlatStyle = FlatStyle.Flat,
                    Size = new Size(120, 28),
                    Location = new Point(130, 86),
                    Cursor = Cursors.Hand
                };
                btnMenu.FlatAppearance.BorderColor = UITheme.Accent;
                btnMenu.FlatAppearance.BorderSize = 1;
                int restId = r.id; string restName = r.name;
                btnMenu.Click += (s, ev) => ShowMenuForRestaurant(restId, restName);

                card.Controls.AddRange(new Control[] { topBar, lblName, lblCuisine, lblAddr, btnMenu });
                contentPanel.Controls.Add(card);

                col++;
                if (col >= 3) { col = 0; yPos += 140; }
            }

            if (restaurants.Count == 0)
            {
                var lbl = UITheme.CreateLabel("No restaurants available yet.", UITheme.FontBody, UITheme.TextMuted,
                    new Size(600, 30), new Point(25, 100));
                lbl.BackColor = Color.Transparent;
                contentPanel.Controls.Add(lbl);
            }

            contentPanel.Controls.Add(lblSub);
        }

        // ─── MENU ─────────────────────────────────────────────
        private void ShowMenu()
        {
            ClearContent("Browse Menu");
            var restaurants = restRepo.GetAll();
            if (restaurants.Count == 0)
            {
                contentPanel.Controls.Add(UITheme.CreateLabel("No restaurants found.", UITheme.FontBody, UITheme.TextMuted, new Size(400, 30), new Point(25, 25)));
                return;
            }
            ShowMenuForRestaurant(restaurants[0].id, restaurants[0].name);
        }

        private void ShowMenuForRestaurant(int restId, string restName)
        {
            ClearContent("Menu — " + restName);

            var items = menuRepo.GetByRestaurant(restId);

            var lblCount = UITheme.CreateLabel($"{items.Count} items available", UITheme.FontBody, UITheme.TextSecondary,
                new Size(400, 25), new Point(25, 15));
            lblCount.BackColor = Color.Transparent;

            var dgv = CreateStyledGrid(new Size(820, 450), new Point(25, 50));
            dgv.Columns.Add("sno", "#");
            dgv.Columns.Add("name", "Item Name");
            dgv.Columns.Add("price", "Price (Rs.)");
            dgv.Columns["sno"].Width = 50;
            dgv.Columns["name"].Width = 500;
            dgv.Columns["price"].Width = 150;

            int i = 1;
            foreach (var item in items)
                dgv.Rows.Add(i++, item.getname(), item.getprice().ToString("N0"));

            if (items.Count == 0)
            {
                var lbl = UITheme.CreateLabel("No menu items for this restaurant.", UITheme.FontBody, UITheme.TextMuted, new Size(600, 30), new Point(25, 70));
                lbl.BackColor = Color.Transparent;
                contentPanel.Controls.Add(lbl);
            }

            contentPanel.Controls.AddRange(new Control[] { lblCount, dgv });
        }

        // ─── PLACE ORDER ──────────────────────────────────────
        private int selectedRestaurantId = -1;
        private List<(string name, float price)> cart = new List<(string, float)>();

        private void ShowPlaceOrder()
        {
            ClearContent("Place Order");
            cart.Clear();

            var restaurants = restRepo.GetAll();

            // Restaurant selector
            var lblRest = UITheme.CreateLabel("Select Restaurant:", UITheme.FontSubhead, UITheme.TextPrimary,
                new Size(200, 28), new Point(25, 15));
            lblRest.BackColor = Color.Transparent;

            var cmbRest = new ComboBox
            {
                Size = new Size(350, 35),
                Location = new Point(25, 48),
                Font = UITheme.FontBody,
                BackColor = UITheme.InputBg,
                ForeColor = UITheme.TextPrimary,
                FlatStyle = FlatStyle.Flat,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            foreach (var r in restaurants) cmbRest.Items.Add(r.name);
            if (cmbRest.Items.Count > 0) cmbRest.SelectedIndex = 0;

            // Menu grid
            var lblMenu = UITheme.CreateLabel("Menu Items (click to add):", UITheme.FontSubhead, UITheme.TextPrimary,
                new Size(300, 28), new Point(25, 100));
            lblMenu.BackColor = Color.Transparent;

            var dgvMenu = CreateStyledGrid(new Size(500, 280), new Point(25, 132));
            dgvMenu.Columns.Add("name", "Item");
            dgvMenu.Columns.Add("price", "Price (Rs.)");
            dgvMenu.Columns["name"].Width = 340;
            dgvMenu.Columns["price"].Width = 120;
            dgvMenu.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            // Cart panel
            var lblCart = UITheme.CreateLabel("Your Cart:", UITheme.FontSubhead, UITheme.TextPrimary,
                new Size(200, 28), new Point(545, 100));
            lblCart.BackColor = Color.Transparent;

            var lstCart = new ListBox
            {
                Size = new Size(300, 200),
                Location = new Point(545, 132),
                Font = UITheme.FontBody,
                BackColor = UITheme.CardBg,
                ForeColor = UITheme.TextPrimary,
                BorderStyle = BorderStyle.None
            };

            var lblTotal = UITheme.CreateLabel("Total: Rs. 0", UITheme.FontSubhead, UITheme.Accent,
                new Size(300, 30), new Point(545, 340));
            lblTotal.BackColor = Color.Transparent;

            var lblDriver = UITheme.CreateLabel("", UITheme.FontSmall, UITheme.Success,
                new Size(800, 24), new Point(25, 430));
            lblDriver.BackColor = Color.Transparent;

            // Refresh menu when restaurant changes
            Action loadMenu = () =>
            {
                dgvMenu.Rows.Clear();
                if (cmbRest.SelectedIndex < 0) return;
                selectedRestaurantId = restaurants[cmbRest.SelectedIndex].id;
                var items = menuRepo.GetByRestaurant(selectedRestaurantId);
                foreach (var item in items)
                    dgvMenu.Rows.Add(item.getname(), item.getprice().ToString("N0"));
            };

            cmbRest.SelectedIndexChanged += (s, e) => { cart.Clear(); lstCart.Items.Clear(); lblTotal.Text = "Total: Rs. 0"; loadMenu(); };
            loadMenu();

            // Add to cart
            dgvMenu.CellDoubleClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                string nm = dgvMenu.Rows[e.RowIndex].Cells[0].Value?.ToString() ?? "";
                float pr = float.Parse(dgvMenu.Rows[e.RowIndex].Cells[1].Value?.ToString() ?? "0");
                cart.Add((nm, pr));
                lstCart.Items.Add($"{nm}  —  Rs.{pr:N0}");
                float t = 0; foreach (var c in cart) t += c.price;
                lblTotal.Text = "Total: Rs. " + t.ToString("N0");
            };

            // Remove from cart
            var btnRemove = UITheme.CreateButton("Remove Selected", Color.FromArgb(80, 30, 30), UITheme.Danger,
                new Size(150, 34), new Point(545, 342));
            btnRemove.Click += (s, e) =>
            {
                if (lstCart.SelectedIndex >= 0)
                {
                    cart.RemoveAt(lstCart.SelectedIndex);
                    lstCart.Items.RemoveAt(lstCart.SelectedIndex);
                    float t = 0; foreach (var c in cart) t += c.price;
                    lblTotal.Text = "Total: Rs. " + t.ToString("N0");
                }
            };
            lblTotal.Location = new Point(545, 380);

            // Place Order button
            var btnOrder = UITheme.CreateButton("🛒  PLACE ORDER", UITheme.Accent, Color.Black,
                new Size(820, 52), new Point(25, 460));
            btnOrder.Click += (s, e) =>
            {
                if (cart.Count == 0) { MessageBox.Show("Add items to cart first!", "Empty Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
                if (selectedRestaurantId < 0) { MessageBox.Show("Select a restaurant first!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                string itemsStr = string.Join(", ", cart.ConvertAll(c => c.name));
                float total = 0; foreach (var c in cart) total += c.price;

                var driver = driverRepo.GetFreeDriver();
                if (driver.name == "N/A") { MessageBox.Show("No drivers available right now. Try again later.", "No Driver", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

                int orderId = orderRepo.PlaceOrder(customerId, selectedRestaurantId, itemsStr, total, driver.name);
                if (orderId > 0)
                {
                    driverRepo.SetAvailability(driver.name, false);
                    MessageBox.Show($"✓  Order #{orderId} placed!\n\nDriver: {driver.name}\nPhone: {driver.phone}\nETA: 30-45 mins",
                        "Order Confirmed", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    cart.Clear(); lstCart.Items.Clear(); lblTotal.Text = "Total: Rs. 0";
                    lblDriver.Text = $"🚗  Driver: {driver.name}  |  📞  {driver.phone}  |  Status: On the way";
                }
                else MessageBox.Show("Failed to place order. Try again.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            };

            var lblHint = UITheme.CreateLabel("💡 Double-click a menu item to add it to cart", UITheme.FontSmall, UITheme.TextMuted,
                new Size(500, 22), new Point(25, 420));
            lblHint.BackColor = Color.Transparent;

            contentPanel.Controls.AddRange(new Control[] {
                lblRest, cmbRest, lblMenu, dgvMenu, lblCart, lstCart, btnRemove, lblTotal, lblHint, lblDriver, btnOrder
            });
        }

        // ─── MY ORDERS ────────────────────────────────────────
        private void ShowMyOrders()
        {
            ClearContent("My Orders");

            var orders = orderRepo.GetByCustomer(customerId);

            var lblCount = UITheme.CreateLabel($"Total orders: {orders.Count}", UITheme.FontBody, UITheme.TextSecondary,
                new Size(400, 25), new Point(25, 15));
            lblCount.BackColor = Color.Transparent;

            var dgv = CreateStyledGrid(new Size(820, 500), new Point(25, 50));
            dgv.Columns.Add("id", "Order #");
            dgv.Columns.Add("rest", "Restaurant");
            dgv.Columns.Add("items", "Items");
            dgv.Columns.Add("total", "Amount");
            dgv.Columns.Add("driver", "Driver");
            dgv.Columns.Add("phone", "Driver Phone");
            dgv.Columns.Add("status", "Status");
            dgv.Columns.Add("date", "Date");
            dgv.Columns["id"].Width = 65;
            dgv.Columns["rest"].Width = 120;
            dgv.Columns["items"].Width = 170;
            dgv.Columns["total"].Width = 80;
            dgv.Columns["driver"].Width = 90;
            dgv.Columns["phone"].Width = 95;
            dgv.Columns["status"].Width = 90;
            dgv.Columns["date"].Width = 100;

            foreach (var o in orders)
            {
                int row = dgv.Rows.Add(
                    "#" + o.getOrderId(), o.getRestaurantName(), o.getItems(),
                    "Rs. " + o.getTotalAmount().ToString("N0"),
                    o.getDriverName(), o.getDriverPhone(),
                    o.getStatus(), o.getOrderDate().ToString("dd/MM/yy HH:mm"));
                ColorStatusRow(dgv, row, o.getStatus());
            }

            if (orders.Count == 0)
            {
                var lbl = UITheme.CreateLabel("No orders found. Place your first order!", UITheme.FontBody, UITheme.TextMuted, new Size(600, 30), new Point(25, 70));
                lbl.BackColor = Color.Transparent;
                contentPanel.Controls.Add(lbl);
            }

            contentPanel.Controls.AddRange(new Control[] { lblCount, dgv });
        }

        // ─── MY BILL ──────────────────────────────────────────
        private void ShowMyBill()
        {
            ClearContent("My Bill Summary");

            var orders = orderRepo.GetByCustomer(customerId);
            float grandTotal = 0;
            foreach (var o in orders) grandTotal += o.getTotalAmount();

            // Summary cards
            MakeStatCard("Total Orders", orders.Count.ToString(), "📦", UITheme.Info, new Point(25, 20));
            float deliveredTotal = 0;
            var delivered = orders.FindAll(o => o.getStatus() == "Delivered");
            foreach (var o in delivered) deliveredTotal += o.getTotalAmount();
            MakeStatCard("Amount Paid", "Rs. " + deliveredTotal.ToString("N0"), "✅", UITheme.Success, new Point(230, 20));
            float pendingTotal = 0;
            var pending = orders.FindAll(o => o.getStatus() != "Delivered");
            foreach (var o in pending) pendingTotal += o.getTotalAmount();
            MakeStatCard("Pending Amount", "Rs. " + pendingTotal.ToString("N0"), "⏳", UITheme.Warning, new Point(435, 20));
            MakeStatCard("Grand Total", "Rs. " + grandTotal.ToString("N0"), "💰", UITheme.Accent, new Point(640, 20));

            var lblDetail = UITheme.CreateLabel("Order-wise Bill", UITheme.FontSubhead, UITheme.TextPrimary,
                new Size(300, 28), new Point(25, 118));
            lblDetail.BackColor = Color.Transparent;

            var dgv = CreateStyledGrid(new Size(820, 370), new Point(25, 150));
            dgv.Columns.Add("id", "Order #");
            dgv.Columns.Add("rest", "Restaurant");
            dgv.Columns.Add("items", "Items");
            dgv.Columns.Add("total", "Amount (Rs.)");
            dgv.Columns.Add("status", "Status");
            dgv.Columns.Add("date", "Date");
            dgv.Columns["id"].Width = 65;
            dgv.Columns["rest"].Width = 130;
            dgv.Columns["items"].Width = 220;
            dgv.Columns["total"].Width = 110;
            dgv.Columns["status"].Width = 100;
            dgv.Columns["date"].Width = 110;

            foreach (var o in orders)
            {
                int row = dgv.Rows.Add(
                    "#" + o.getOrderId(), o.getRestaurantName(), o.getItems(),
                    o.getTotalAmount().ToString("N0"),
                    o.getStatus(), o.getOrderDate().ToString("dd/MM/yy"));
                ColorStatusRow(dgv, row, o.getStatus());
            }

            contentPanel.Controls.AddRange(new Control[] { lblDetail, dgv });
        }

        // ─── TRACK DELIVERY ───────────────────────────────────
        private void ShowTrackDelivery()
        {
            ClearContent("Track My Delivery");

            var orders = orderRepo.GetByCustomer(customerId);
            var activeOrders = orders.FindAll(o => o.getStatus() != "Delivered" && o.getStatus() != "Cancelled");

            var lblSub = UITheme.CreateLabel("Live tracking for your active orders", UITheme.FontBody, UITheme.TextSecondary,
                new Size(600, 25), new Point(25, 15));
            lblSub.BackColor = Color.Transparent;

            if (activeOrders.Count == 0)
            {
                var lblEmpty = UITheme.CreateLabel("No active deliveries at the moment. 🎉", UITheme.FontBody, UITheme.TextMuted, new Size(600, 30), new Point(25, 60));
                lblEmpty.BackColor = Color.Transparent;
                contentPanel.Controls.AddRange(new Control[] { lblSub, lblEmpty });
                return;
            }

            int yPos = 50;
            foreach (var o in activeOrders)
            {
                var card = new Panel { Size = new Size(820, 170), Location = new Point(25, yPos), BackColor = UITheme.CardBg };

                // Top bar
                var topBar = new Panel { Size = new Size(820, 4), Location = new Point(0, 0), BackColor = UITheme.Accent };

                var lblOrderId = UITheme.CreateLabel($"Order #{o.getOrderId()} — {o.getRestaurantName()}", new Font("Segoe UI", 11, FontStyle.Bold), UITheme.TextPrimary, new Size(500, 26), new Point(15, 14));
                lblOrderId.BackColor = Color.Transparent;
                var lblItems = UITheme.CreateLabel($"Items: {o.getItems()}", UITheme.FontSmall, UITheme.TextSecondary, new Size(600, 20), new Point(15, 42));
                lblItems.BackColor = Color.Transparent;
                var lblAmt = UITheme.CreateLabel($"Amount: Rs. {o.getTotalAmount():N0}", UITheme.FontSmall, UITheme.TextSecondary, new Size(300, 20), new Point(15, 62));
                lblAmt.BackColor = Color.Transparent;

                // Driver info
                var driverBox = new Panel { Size = new Size(250, 70), Location = new Point(550, 30), BackColor = Color.FromArgb(40, 40, 55) };
                var lblDrTitle = UITheme.CreateLabel("🚗 Your Driver", UITheme.FontSmall, UITheme.TextMuted, new Size(230, 20), new Point(10, 8));
                lblDrTitle.BackColor = Color.Transparent;
                var lblDrName = UITheme.CreateLabel(o.getDriverName(), new Font("Segoe UI", 10, FontStyle.Bold), UITheme.TextPrimary, new Size(230, 22), new Point(10, 26));
                lblDrName.BackColor = Color.Transparent;
                var lblDrPhone = UITheme.CreateLabel("📞 " + o.getDriverPhone(), UITheme.FontSmall, UITheme.Accent, new Size(230, 20), new Point(10, 48));
                lblDrPhone.BackColor = Color.Transparent;
                driverBox.Controls.AddRange(new Control[] { lblDrTitle, lblDrName, lblDrPhone });

                // Status progress bar
                string[] steps = { "Order Placed", "Confirmed", "Preparing", "On the Way", "Delivered" };
                int currentStep = Array.IndexOf(new[] { "Pending", "Confirmed", "Preparing", "On the Way", "Delivered" }, o.getStatus());
                if (currentStep < 0) currentStep = 0;

                for (int i = 0; i < steps.Length; i++)
                {
                    bool done = i <= currentStep;
                    var dot = new Panel
                    {
                        Size = new Size(16, 16),
                        Location = new Point(15 + i * 155, 105),
                        BackColor = done ? UITheme.Accent : UITheme.BorderColor
                    };
                    var stepLbl = new Label
                    {
                        Text = steps[i],
                        Font = new Font("Segoe UI", 7),
                        ForeColor = done ? UITheme.Accent : UITheme.TextMuted,
                        Size = new Size(80, 16),
                        Location = new Point(5 + i * 155, 125),
                        BackColor = Color.Transparent,
                        TextAlign = ContentAlignment.MiddleCenter
                    };
                    if (i < steps.Length - 1)
                    {
                        var line = new Panel
                        {
                            Size = new Size(139, 2),
                            Location = new Point(31 + i * 155, 112),
                            BackColor = done ? UITheme.Accent : UITheme.BorderColor
                        };
                        card.Controls.Add(line);
                    }
                    card.Controls.AddRange(new Control[] { dot, stepLbl });
                }

                var lblStatusBadge = new Label
                {
                    Text = o.getStatus(),
                    Font = UITheme.FontBtnSm,
                    ForeColor = UITheme.DarkBg,
                    Size = new Size(110, 26),
                    Location = new Point(550, 108),
                    BackColor = GetStatusColor(o.getStatus()),
                    TextAlign = ContentAlignment.MiddleCenter
                };

                card.Controls.AddRange(new Control[] { topBar, lblOrderId, lblItems, lblAmt, driverBox, lblStatusBadge });
                contentPanel.Controls.Add(card);
                yPos += 185;
            }

            contentPanel.Controls.Add(lblSub);
        }

        // ─── COMPLAINT ────────────────────────────────────────
        private void ShowComplaint()
        {
            ClearContent("Submit a Complaint");

            var lblSub = UITheme.CreateLabel("Tell us about your issue and we'll resolve it promptly.", UITheme.FontBody, UITheme.TextSecondary,
                new Size(700, 25), new Point(25, 15));
            lblSub.BackColor = Color.Transparent;

            // Form
            var formCard = new Panel { Size = new Size(450, 320), Location = new Point(25, 50), BackColor = UITheme.CardBg };
            var cardAccent = new Panel { Size = new Size(450, 4), Location = new Point(0, 0), BackColor = UITheme.Accent };

            var lblSubject = UITheme.CreateLabel("Subject", UITheme.FontSmall, UITheme.TextSecondary, new Size(200, 20), new Point(15, 18));
            lblSubject.BackColor = Color.Transparent;
            var txtSubject = UITheme.CreateInput("", new Size(415, 36), new Point(15, 40));

            var lblMsg = UITheme.CreateLabel("Message", UITheme.FontSmall, UITheme.TextSecondary, new Size(200, 20), new Point(15, 88));
            lblMsg.BackColor = Color.Transparent;
            var txtMsg = new TextBox
            {
                Size = new Size(415, 120),
                Location = new Point(15, 110),
                Font = UITheme.FontBody,
                BackColor = UITheme.InputBg,
                ForeColor = UITheme.TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                Multiline = true
            };

            var lblErr = new Label { Text = "", Font = UITheme.FontSmall, ForeColor = UITheme.Danger, Size = new Size(415, 20), Location = new Point(15, 236), BackColor = Color.Transparent };

            var btnSubmit = UITheme.CreateButton("SUBMIT COMPLAINT", UITheme.Accent, Color.Black, new Size(415, 44), new Point(15, 260));
            btnSubmit.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtSubject.Text) || string.IsNullOrWhiteSpace(txtMsg.Text))
                { lblErr.Text = "⚠  Please fill all fields."; return; }

                bool ok = compRepo.Submit(customerId, txtSubject.Text.Trim(), txtMsg.Text.Trim());
                if (ok)
                {
                    MessageBox.Show("✓  Complaint submitted successfully!\nOur team will contact you soon.", "Submitted",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    txtSubject.Clear(); txtMsg.Clear(); lblErr.Text = "";
                }
                else lblErr.Text = "✗  Failed to submit. Try again.";
            };

            formCard.Controls.AddRange(new Control[] { cardAccent, lblSubject, txtSubject, lblMsg, txtMsg, lblErr, btnSubmit });

            // Previous complaints
            var lblPrev = UITheme.CreateLabel("Previous Complaints", UITheme.FontSubhead, UITheme.TextPrimary, new Size(300, 28), new Point(490, 50));
            lblPrev.BackColor = Color.Transparent;

            var dgv = CreateStyledGrid(new Size(335, 320), new Point(490, 84));
            dgv.Columns.Add("sub", "Subject");
            dgv.Columns.Add("status", "Status");
            dgv.Columns.Add("date", "Date");
            dgv.Columns["sub"].Width = 170;
            dgv.Columns["status"].Width = 80;
            dgv.Columns["date"].Width = 75;

            var prevComplaints = compRepo.GetByCustomer(customerId);
            foreach (var c in prevComplaints)
                dgv.Rows.Add(c.subject, c.status, c.date.ToString("dd/MM/yy"));

            contentPanel.Controls.AddRange(new Control[] { lblSub, formCard, lblPrev, dgv });
        }

        // ─── LOGOUT ──────────────────────────────────────────
        private void DoLogout()
        {
            if (MessageBox.Show("Are you sure you want to logout?", "Logout", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                this.Close();
        }

        // ─── HELPERS ──────────────────────────────────────────
        private DataGridView CreateStyledGrid(Size size, Point loc)
        {
            var dgv = new DataGridView
            {
                Size = size,
                Location = loc,
                BackgroundColor = UITheme.CardBg,
                GridColor = UITheme.BorderColor,
                BorderStyle = BorderStyle.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = UITheme.CardBg,
                    ForeColor = UITheme.TextPrimary,
                    Font = UITheme.FontSmall,
                    SelectionBackColor = Color.FromArgb(255, 140, 0, 40),
                    SelectionForeColor = UITheme.TextPrimary
                },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(35, 35, 50),
                    ForeColor = UITheme.Accent,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    SelectionBackColor = Color.FromArgb(35, 35, 50)
                },
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 36,
                RowHeadersVisible = false,
                AllowUserToAddRows = false,
                ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.None,
                RowTemplate = { Height = 32 }
            };
            dgv.EnableHeadersVisualStyles = false;
            return dgv;
        }

        private void ColorStatusRow(DataGridView dgv, int row, string status)
        {
            Color c = GetStatusColor(status);
            foreach (DataGridViewCell cell in dgv.Rows[row].Cells)
                cell.Style.ForeColor = c == UITheme.CardBg ? UITheme.TextPrimary : c;
        }

        private Color GetStatusColor(string status)
        {
            switch (status)
            {
                case "Delivered":   return UITheme.Success;
                case "On the Way":  return UITheme.Info;
                case "Preparing":   return UITheme.Warning;
                case "Confirmed":   return UITheme.AccentLight;
                case "Pending":     return UITheme.TextSecondary;
                case "Cancelled":   return UITheme.Danger;
                default:            return UITheme.TextPrimary;
            }
        }
    }
}
