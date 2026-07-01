using System;
using System.Drawing;
using System.Windows.Forms;
using midproject_winform.DL;
using midproject_winform.BL;

namespace midproject_winform
{
    public class MainForm : Form
    {
        private Panel sidebar, contentPanel;
        private Label lblTitle;
        private RestaurantRepo restRepo = new RestaurantRepo();
        private MenuItemRepo menuRepo = new MenuItemRepo();
        private OrderRepo orderRepo = new OrderRepo();
        private DriverRepo driverRepo = new DriverRepo();
        private CustomerRepo custRepo = new CustomerRepo();
        private Button activeBtn;

        public MainForm()
        {
            SetupUI();
            ShowOrders();
        }

        private void SetupUI()
        {
            this.Text = "FoodExpress — Admin Panel";
            this.Size = new Size(1100, 700);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = UITheme.DarkBg;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            sidebar = new Panel { Size = new Size(220, 700), Location = new Point(0, 0), BackColor = Color.FromArgb(18, 18, 26) };
            var sideAccent = new Panel { Size = new Size(4, 700), Location = new Point(216, 0), BackColor = UITheme.Danger };
            sidebar.Controls.Add(sideAccent);

            var logoPanel = new Panel { Size = new Size(216, 75), Location = new Point(0, 0), BackColor = Color.FromArgb(15, 15, 22) };
            var lblLogo = new Label
            {
                Text = "🍔 Admin Panel",
                Font = new Font("Segoe UI", 12, FontStyle.Bold),
                ForeColor = UITheme.Danger,
                Size = new Size(210, 50),
                Location = new Point(3, 12),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };
            logoPanel.Controls.Add(lblLogo);

            string[] navLabels = { "📦  Orders", "🍽  Restaurants", "🚗  Drivers", "📋  Menu Items", "👥  Customers" };
            Action[] navActions = { ShowOrders, ShowRestaurants, ShowDrivers, ShowMenuItems, ShowCustomers };
            Button[] btns = new Button[navLabels.Length];

            for (int i = 0; i < navLabels.Length; i++)
            {
                int idx = i;
                var btn = new Button
                {
                    Text = navLabels[i],
                    Size = new Size(205, 44),
                    Location = new Point(5, 90 + i * 50),
                    Font = UITheme.FontSidebar,
                    ForeColor = UITheme.TextSecondary,
                    BackColor = Color.Transparent,
                    FlatStyle = FlatStyle.Flat,
                    TextAlign = ContentAlignment.MiddleLeft,
                    Padding = new Padding(12, 0, 0, 0),
                    Cursor = Cursors.Hand
                };
                btn.FlatAppearance.BorderSize = 0;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(40, 20, 20);
                btn.Click += (s, e) => { SetActive((Button)s); navActions[idx](); };
                btns[i] = btn;
                sidebar.Controls.Add(btn);
                if (idx == 0) { activeBtn = btn; SetActive(btn); }
            }

            sidebar.Controls.Add(logoPanel);

            var header = new Panel { Size = new Size(880, 60), Location = new Point(220, 0), BackColor = UITheme.CardBg };
            lblTitle = new Label
            {
                Text = "Orders",
                Font = new Font("Segoe UI", 16, FontStyle.Bold),
                ForeColor = UITheme.TextPrimary,
                Size = new Size(700, 40),
                Location = new Point(20, 10),
                BackColor = Color.Transparent
            };
            header.Controls.Add(lblTitle);

            contentPanel = new Panel { Size = new Size(880, 640), Location = new Point(220, 60), BackColor = UITheme.DarkBg, AutoScroll = true };

            this.Controls.AddRange(new Control[] { sidebar, header, contentPanel });
        }

        private void SetActive(Button btn)
        {
            if (activeBtn != null) { activeBtn.BackColor = Color.Transparent; activeBtn.ForeColor = UITheme.TextSecondary; }
            btn.BackColor = Color.FromArgb(50, 20, 20);
            btn.ForeColor = UITheme.Danger;
            activeBtn = btn;
        }

        private void ClearContent(string title)
        {
            lblTitle.Text = title;
            contentPanel.Controls.Clear();
        }

        // ─────────────────────────────────────────────
        //  ORDERS
        // ─────────────────────────────────────────────
        private void ShowOrders()
        {
            ClearContent("All Orders");
            var orders = orderRepo.GetAll();

            var dgv = MakeGrid(new Size(840, 530), new Point(20, 20));
            dgv.Columns.Add("id", "Order #"); dgv.Columns.Add("cust", "Customer");
            dgv.Columns.Add("rest", "Restaurant"); dgv.Columns.Add("items", "Items");
            dgv.Columns.Add("total", "Amount"); dgv.Columns.Add("driver", "Driver");
            dgv.Columns.Add("status", "Status"); dgv.Columns.Add("date", "Date");
            dgv.Columns["id"].Width = 60; dgv.Columns["cust"].Width = 110;
            dgv.Columns["rest"].Width = 110; dgv.Columns["items"].Width = 155;
            dgv.Columns["total"].Width = 75; dgv.Columns["driver"].Width = 90;
            dgv.Columns["status"].Width = 90; dgv.Columns["date"].Width = 80;

            var updateCol = new DataGridViewButtonColumn { Name = "upd", HeaderText = "Update", Text = "Update", UseColumnTextForButtonValue = true, Width = 65 };
            dgv.Columns.Add(updateCol);

            foreach (var o in orders)
                dgv.Rows.Add("#" + o.getOrderId(), o.getCustomerName(), o.getRestaurantName(),
                    o.getItems(), "Rs." + o.getTotalAmount().ToString("N0"),
                    o.getDriverName(), o.getStatus(), o.getOrderDate().ToString("dd/MM/yy"));

            dgv.CellClick += (s, e) =>
            {
                if (e.ColumnIndex == dgv.Columns["upd"].Index && e.RowIndex >= 0)
                {
                    string idStr = dgv.Rows[e.RowIndex].Cells["id"].Value.ToString().TrimStart('#');
                    int orderId = int.Parse(idStr);
                    new UpdateStatusForm(orderId, orderRepo, driverRepo, () => ShowOrders()).ShowDialog();
                }
            };

            contentPanel.Controls.Add(dgv);
        }

        // ─────────────────────────────────────────────
        //  RESTAURANTS
        // ─────────────────────────────────────────────
        private void ShowRestaurants()
        {
            ClearContent("Restaurants");
            var list = restRepo.GetAll();

            var btnAdd = UITheme.CreateButton("+ Add Restaurant", UITheme.Accent, Color.Black, new Size(170, 35), new Point(20, 14));
            btnAdd.Click += (s, e) => ShowAddRestaurantDialog(() => ShowRestaurants());

            var dgv = MakeGrid(new Size(840, 490), new Point(20, 60));
            dgv.Columns.Add("id", "ID"); dgv.Columns.Add("name", "Name");
            dgv.Columns.Add("cuisine", "Cuisine"); dgv.Columns.Add("addr", "Address");
            dgv.Columns["id"].Width = 45; dgv.Columns["name"].Width = 180;
            dgv.Columns["cuisine"].Width = 130; dgv.Columns["addr"].Width = 300;

            var delCol = new DataGridViewButtonColumn { Name = "del", HeaderText = "Delete", Text = "🗑 Delete", UseColumnTextForButtonValue = true, Width = 80 };
            var editCol = new DataGridViewButtonColumn { Name = "edt", HeaderText = "Edit", Text = "✏ Edit", UseColumnTextForButtonValue = true, Width = 70 };
            dgv.Columns.Add(delCol); dgv.Columns.Add(editCol);

            foreach (var r in list)
                dgv.Rows.Add(r.id, r.name, r.cuisine, r.address);

            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                int id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["id"].Value);
                string name = dgv.Rows[e.RowIndex].Cells["name"].Value.ToString();
                if (e.ColumnIndex == dgv.Columns["del"].Index)
                {
                    if (MessageBox.Show($"Delete restaurant '{name}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        restRepo.Delete(id);
                        ShowRestaurants();
                    }
                }
                else if (e.ColumnIndex == dgv.Columns["edt"].Index)
                {
                    string cuisine = dgv.Rows[e.RowIndex].Cells["cuisine"].Value.ToString();
                    string addr = dgv.Rows[e.RowIndex].Cells["addr"].Value.ToString();
                    ShowEditRestaurantDialog(id, name, cuisine, addr, () => ShowRestaurants());
                }
            };

            contentPanel.Controls.AddRange(new Control[] { btnAdd, dgv });
        }

        private void ShowAddRestaurantDialog(Action onDone)
        {
            var dlg = MakeDialog("Add Restaurant", 420, 340);
            var lblN = MakeLabel("Restaurant Name:", new Point(25, 20)); var txtN = MakeInput(new Point(25, 42), 360);
            var lblC = MakeLabel("Cuisine:", new Point(25, 85)); var txtC = MakeInput(new Point(25, 107), 360);
            var lblA = MakeLabel("Address:", new Point(25, 150)); var txtA = MakeInput(new Point(25, 172), 360);
            var btnSave = UITheme.CreateButton("ADD RESTAURANT", UITheme.Accent, Color.Black, new Size(360, 46), new Point(25, 225));
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtN.Text)) { MessageBox.Show("Name required!", "Error"); return; }
                if (restRepo.Add(txtN.Text.Trim(), txtC.Text.Trim(), txtA.Text.Trim()))
                { MessageBox.Show("✓ Restaurant added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); dlg.Close(); onDone(); }
                else MessageBox.Show("Failed to add restaurant.", "Error");
            };
            dlg.Controls.AddRange(new Control[] { lblN, txtN, lblC, txtC, lblA, txtA, btnSave });
            dlg.ShowDialog();
        }

        private void ShowEditRestaurantDialog(int id, string name, string cuisine, string addr, Action onDone)
        {
            var dlg = MakeDialog("Edit Restaurant", 420, 340);
            var lblN = MakeLabel("Restaurant Name:", new Point(25, 20)); var txtN = MakeInput(new Point(25, 42), 360); txtN.Text = name;
            var lblC = MakeLabel("Cuisine:", new Point(25, 85)); var txtC = MakeInput(new Point(25, 107), 360); txtC.Text = cuisine;
            var lblA = MakeLabel("Address:", new Point(25, 150)); var txtA = MakeInput(new Point(25, 172), 360); txtA.Text = addr;
            var btnSave = UITheme.CreateButton("SAVE CHANGES", UITheme.Warning, Color.Black, new Size(360, 46), new Point(25, 225));
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtN.Text)) { MessageBox.Show("Name required!", "Error"); return; }
                if (restRepo.Update(id, txtN.Text.Trim(), txtC.Text.Trim(), txtA.Text.Trim()))
                { MessageBox.Show("✓ Restaurant updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); dlg.Close(); onDone(); }
                else MessageBox.Show("Failed to update.", "Error");
            };
            dlg.Controls.AddRange(new Control[] { lblN, txtN, lblC, txtC, lblA, txtA, btnSave });
            dlg.ShowDialog();
        }

        // ─────────────────────────────────────────────
        //  DRIVERS
        // ─────────────────────────────────────────────
        private void ShowDrivers()
        {
            ClearContent("Drivers");
            var drivers = driverRepo.GetAllFull();

            var btnAdd = UITheme.CreateButton("+ Add Driver", UITheme.Accent, Color.Black, new Size(140, 35), new Point(20, 14));
            btnAdd.Click += (s, e) => ShowAddDriverDialog(() => ShowDrivers());

            var dgv = MakeGrid(new Size(840, 490), new Point(20, 60));
            dgv.Columns.Add("id", "ID"); dgv.Columns.Add("name", "Name");
            dgv.Columns.Add("phone", "Phone"); dgv.Columns.Add("veh", "Vehicle Reg.");
            dgv.Columns.Add("avail", "Available");
            dgv.Columns["id"].Width = 45; dgv.Columns["name"].Width = 180;
            dgv.Columns["phone"].Width = 130; dgv.Columns["veh"].Width = 130; dgv.Columns["avail"].Width = 90;

            var delCol = new DataGridViewButtonColumn { Name = "del", HeaderText = "Delete", Text = "🗑 Delete", UseColumnTextForButtonValue = true, Width = 80 };
            var editCol = new DataGridViewButtonColumn { Name = "edt", HeaderText = "Edit", Text = "✏ Edit", UseColumnTextForButtonValue = true, Width = 70 };
            dgv.Columns.Add(delCol); dgv.Columns.Add(editCol);

            foreach (var d in drivers)
                dgv.Rows.Add(d.id, d.name, d.phone, d.vehicleReg, d.isAvailable ? "Yes" : "No");

            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                int id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["id"].Value);
                string dname = dgv.Rows[e.RowIndex].Cells["name"].Value.ToString();
                if (e.ColumnIndex == dgv.Columns["del"].Index)
                {
                    if (MessageBox.Show($"Delete driver '{dname}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    { driverRepo.Delete(id); ShowDrivers(); }
                }
                else if (e.ColumnIndex == dgv.Columns["edt"].Index)
                {
                    string phone = dgv.Rows[e.RowIndex].Cells["phone"].Value.ToString();
                    string veh = dgv.Rows[e.RowIndex].Cells["veh"].Value.ToString();
                    bool avail = dgv.Rows[e.RowIndex].Cells["avail"].Value.ToString() == "Yes";
                    ShowEditDriverDialog(id, dname, phone, veh, avail, () => ShowDrivers());
                }
            };

            contentPanel.Controls.AddRange(new Control[] { btnAdd, dgv });
        }

        private void ShowAddDriverDialog(Action onDone)
        {
            var dlg = MakeDialog("Add Driver", 420, 320);
            var lblN = MakeLabel("Driver Name:", new Point(25, 20)); var txtN = MakeInput(new Point(25, 42), 360);
            var lblP = MakeLabel("Phone:", new Point(25, 85)); var txtP = MakeInput(new Point(25, 107), 360);
            var lblV = MakeLabel("Vehicle Reg.:", new Point(25, 150)); var txtV = MakeInput(new Point(25, 172), 360);
            var btnSave = UITheme.CreateButton("ADD DRIVER", UITheme.Accent, Color.Black, new Size(360, 46), new Point(25, 220));
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtN.Text) || string.IsNullOrWhiteSpace(txtP.Text)) { MessageBox.Show("Name and phone required!", "Error"); return; }
                if (driverRepo.Add(txtN.Text.Trim(), txtP.Text.Trim(), txtV.Text.Trim()))
                { MessageBox.Show("✓ Driver added!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); dlg.Close(); onDone(); }
                else MessageBox.Show("Failed to add driver.", "Error");
            };
            dlg.Controls.AddRange(new Control[] { lblN, txtN, lblP, txtP, lblV, txtV, btnSave });
            dlg.ShowDialog();
        }

        private void ShowEditDriverDialog(int id, string name, string phone, string veh, bool avail, Action onDone)
        {
            var dlg = MakeDialog("Edit Driver", 420, 360);
            var lblN = MakeLabel("Driver Name:", new Point(25, 20)); var txtN = MakeInput(new Point(25, 42), 360); txtN.Text = name;
            var lblP = MakeLabel("Phone:", new Point(25, 85)); var txtP = MakeInput(new Point(25, 107), 360); txtP.Text = phone;
            var lblV = MakeLabel("Vehicle Reg.:", new Point(25, 150)); var txtV = MakeInput(new Point(25, 172), 360); txtV.Text = veh;
            var chkAvail = new CheckBox
            {
                Text = "Available for delivery", Checked = avail,
                Font = UITheme.FontBody, ForeColor = UITheme.TextPrimary,
                Location = new Point(25, 220), Size = new Size(250, 28), BackColor = Color.Transparent
            };
            var btnSave = UITheme.CreateButton("SAVE CHANGES", UITheme.Warning, Color.Black, new Size(360, 46), new Point(25, 258));
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtN.Text)) { MessageBox.Show("Name required!", "Error"); return; }
                if (driverRepo.Update(id, txtN.Text.Trim(), txtP.Text.Trim(), txtV.Text.Trim(), chkAvail.Checked))
                { MessageBox.Show("✓ Driver updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); dlg.Close(); onDone(); }
                else MessageBox.Show("Failed to update.", "Error");
            };
            dlg.Controls.AddRange(new Control[] { lblN, txtN, lblP, txtP, lblV, txtV, chkAvail, btnSave });
            dlg.ShowDialog();
        }

        // ─────────────────────────────────────────────
        //  MENU ITEMS
        // ─────────────────────────────────────────────
        private void ShowMenuItems()
        {
            ClearContent("Menu Items");
            var rests = restRepo.GetAll();
            var cmbRest = new ComboBox
            {
                Size = new Size(280, 35), Location = new Point(20, 18),
                Font = UITheme.FontBody, BackColor = UITheme.InputBg,
                ForeColor = UITheme.TextPrimary, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat
            };
            foreach (var r in rests) cmbRest.Items.Add(r.name);
            if (cmbRest.Items.Count > 0) cmbRest.SelectedIndex = 0;

            var btnAddItem = UITheme.CreateButton("+ Add Item", UITheme.Accent, Color.Black, new Size(130, 35), new Point(320, 18));

            var dgv = MakeGrid(new Size(840, 460), new Point(20, 65));
            dgv.Columns.Add("id", "ID"); dgv.Columns.Add("name", "Item Name"); dgv.Columns.Add("price", "Price (Rs.)");
            dgv.Columns["id"].Width = 50; dgv.Columns["name"].Width = 430; dgv.Columns["price"].Width = 130;

            var delCol = new DataGridViewButtonColumn { Name = "del", HeaderText = "Delete", Text = "🗑 Delete", UseColumnTextForButtonValue = true, Width = 80 };
            var editCol = new DataGridViewButtonColumn { Name = "edt", HeaderText = "Edit", Text = "✏ Edit", UseColumnTextForButtonValue = true, Width = 70 };
            dgv.Columns.Add(delCol); dgv.Columns.Add(editCol);

            Action loadItems = () =>
            {
                dgv.Rows.Clear();
                if (cmbRest.SelectedIndex < 0) return;
                int rid = rests[cmbRest.SelectedIndex].id;
                foreach (var m in menuRepo.GetByRestaurantFull(rid))
                    dgv.Rows.Add(m.id, m.name, m.price);
            };

            cmbRest.SelectedIndexChanged += (s, e) => loadItems();
            btnAddItem.Click += (s, e) =>
            {
                if (cmbRest.SelectedIndex < 0) return;
                int rid = rests[cmbRest.SelectedIndex].id;
                new AddMenuItemForm(rid).ShowDialog();
                loadItems();
            };

            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0) return;
                int itemId = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["id"].Value);
                string iname = dgv.Rows[e.RowIndex].Cells["name"].Value.ToString();
                if (e.ColumnIndex == dgv.Columns["del"].Index)
                {
                    if (MessageBox.Show($"Delete '{iname}'?", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    { menuRepo.Delete(itemId); loadItems(); }
                }
                else if (e.ColumnIndex == dgv.Columns["edt"].Index)
                {
                    float price = Convert.ToSingle(dgv.Rows[e.RowIndex].Cells["price"].Value);
                    ShowEditMenuItemDialog(itemId, iname, price, loadItems);
                }
            };

            loadItems();
            contentPanel.Controls.AddRange(new Control[] { cmbRest, btnAddItem, dgv });
        }

        private void ShowEditMenuItemDialog(int id, string name, float price, Action onDone)
        {
            var dlg = MakeDialog("Edit Menu Item", 400, 250);
            var lblN = MakeLabel("Item Name:", new Point(25, 20)); var txtN = MakeInput(new Point(25, 42), 345); txtN.Text = name;
            var lblP = MakeLabel("Price (Rs.):", new Point(25, 95)); var txtP = MakeInput(new Point(25, 117), 345); txtP.Text = price.ToString();
            var btnSave = UITheme.CreateButton("SAVE CHANGES", UITheme.Warning, Color.Black, new Size(345, 46), new Point(25, 168));
            btnSave.Click += (s, e) =>
            {
                if (string.IsNullOrWhiteSpace(txtN.Text)) { MessageBox.Show("Name required!", "Error"); return; }
                if (!float.TryParse(txtP.Text, out float newPrice)) { MessageBox.Show("Invalid price!", "Error"); return; }
                if (menuRepo.Update(id, txtN.Text.Trim(), newPrice))
                { MessageBox.Show("✓ Item updated!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information); dlg.Close(); onDone(); }
                else MessageBox.Show("Failed to update.", "Error");
            };
            dlg.Controls.AddRange(new Control[] { lblN, txtN, lblP, txtP, btnSave });
            dlg.ShowDialog();
        }

        // ─────────────────────────────────────────────
        //  CUSTOMERS
        // ─────────────────────────────────────────────
        private void ShowCustomers()
        {
            ClearContent("Customers");
            var customers = custRepo.GetAll();

            var dgv = MakeGrid(new Size(840, 530), new Point(20, 20));
            dgv.Columns.Add("id", "ID"); dgv.Columns.Add("name", "Name");
            dgv.Columns.Add("email", "Email"); dgv.Columns.Add("phone", "Phone"); dgv.Columns.Add("address", "Address");
            dgv.Columns["id"].Width = 45; dgv.Columns["name"].Width = 150;
            dgv.Columns["email"].Width = 185; dgv.Columns["phone"].Width = 120; dgv.Columns["address"].Width = 220;

            var delCol = new DataGridViewButtonColumn { Name = "del", HeaderText = "Remove", Text = "🗑 Remove", UseColumnTextForButtonValue = true, Width = 85 };
            dgv.Columns.Add(delCol);

            foreach (var c in customers)
                dgv.Rows.Add(c.id, c.name, c.email, c.phone, c.address);

            dgv.CellClick += (s, e) =>
            {
                if (e.RowIndex < 0 || e.ColumnIndex != dgv.Columns["del"].Index) return;
                int id = Convert.ToInt32(dgv.Rows[e.RowIndex].Cells["id"].Value);
                string cname = dgv.Rows[e.RowIndex].Cells["name"].Value.ToString();
                if (MessageBox.Show($"Remove customer '{cname}'?\nThis will also delete their orders and complaints.", "Confirm Delete",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    custRepo.Delete(id);
                    ShowCustomers();
                }
            };

            contentPanel.Controls.Add(dgv);
        }

        // ─────────────────────────────────────────────
        //  HELPERS
        // ─────────────────────────────────────────────
        private Form MakeDialog(string title, int w, int h)
        {
            return new Form
            {
                Text = title, Size = new Size(w, h),
                StartPosition = FormStartPosition.CenterScreen,
                BackColor = UITheme.DarkBg,
                FormBorderStyle = FormBorderStyle.FixedSingle,
                MaximizeBox = false
            };
        }

        private Label MakeLabel(string text, Point loc)
        {
            var lbl = UITheme.CreateLabel(text, UITheme.FontSmall, UITheme.TextSecondary, new Size(360, 22), loc);
            lbl.BackColor = Color.Transparent;
            return lbl;
        }

        private TextBox MakeInput(Point loc, int width)
        {
            return UITheme.CreateInput("", new Size(width, 36), loc);
        }

        private DataGridView MakeGrid(Size size, Point loc)
        {
            var dgv = new DataGridView
            {
                Size = size, Location = loc,
                BackgroundColor = UITheme.CardBg,
                GridColor = UITheme.BorderColor,
                BorderStyle = BorderStyle.None,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = UITheme.CardBg, ForeColor = UITheme.TextPrimary,
                    Font = UITheme.FontSmall,
                    SelectionBackColor = Color.FromArgb(50, 20, 20),
                    SelectionForeColor = UITheme.TextPrimary
                },
                ColumnHeadersDefaultCellStyle = new DataGridViewCellStyle
                {
                    BackColor = Color.FromArgb(30, 15, 15), ForeColor = UITheme.Danger,
                    Font = new Font("Segoe UI", 9, FontStyle.Bold),
                    SelectionBackColor = Color.FromArgb(30, 15, 15)
                },
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                ColumnHeadersHeight = 36, RowHeadersVisible = false,
                AllowUserToAddRows = false, ReadOnly = true,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowTemplate = { Height = 30 }
            };
            dgv.EnableHeadersVisualStyles = false;
            return dgv;
        }
    }
}
