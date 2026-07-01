using System;
using System.Drawing;
using System.Windows.Forms;
using midproject_winform.BL;
using midproject_winform.DL;

namespace midproject_winform
{
    public partial class AddMenuItemForm : Form
    {
        private int restaurantId;
        private MenuItemRepo menuRepo = new MenuItemRepo();
        private TextBox txtName;
        private TextBox txtPrice;

        public AddMenuItemForm(int restaurantId)
        {
            this.restaurantId = restaurantId;

            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Add Menu Item";
            this.Size = new Size(380, 300);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = Color.FromArgb(18, 18, 18);
            this.FormBorderStyle = FormBorderStyle.FixedSingle;

            Label lblTitle = new Label
            {
                Text = "ADD MENU ITEM",
                Font = new Font("Segoe UI", 14, FontStyle.Bold),
                ForeColor = Color.FromArgb(255, 193, 7),
                Size = new Size(340, 40),
                Location = new Point(10, 15),
                TextAlign = ContentAlignment.MiddleCenter
            };

            Label lblName = new Label
            {
                Text = "Item Name:",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.White,
                Location = new Point(30, 80),
                Size = new Size(100, 25)
            };

            txtName = new TextBox
            {
                Location = new Point(140, 80),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(45, 45, 45),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Label lblPrice = new Label
            {
                Text = "Price (Rs.):",
                Font = new Font("Segoe UI", 10),
                ForeColor = Color.White,
                Location = new Point(30, 130),
                Size = new Size(100, 25)
            };

            txtPrice = new TextBox
            {
                Location = new Point(140, 130),
                Size = new Size(200, 30),
                Font = new Font("Segoe UI", 10),
                BackColor = Color.FromArgb(45, 45, 45),
                ForeColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            Button btnAdd = new Button
            {
                Text = "ADD ITEM",
                Location = new Point(80, 190),
                Size = new Size(200, 45),
                Font = new Font("Segoe UI", 11, FontStyle.Bold),
                BackColor = Color.FromArgb(255, 193, 7),
                ForeColor = Color.Black,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnAdd.FlatAppearance.BorderSize = 0;
            btnAdd.Click += (s, e) =>
            {
                if (string.IsNullOrEmpty(txtName.Text) || string.IsNullOrEmpty(txtPrice.Text))
                {
                    MessageBox.Show("Please fill all fields!", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
                menuRepo.Add(new Menuitems(txtName.Text, float.Parse(txtPrice.Text)), restaurantId);
                MessageBox.Show("Menu item added!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            };

            this.Controls.AddRange(new Control[] {
                lblTitle, lblName, txtName,
                lblPrice, txtPrice, btnAdd
            });
        }

        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(380, 300);
            this.Name = "AddMenuItemForm";
            this.ResumeLayout(false);
        }
    }
}