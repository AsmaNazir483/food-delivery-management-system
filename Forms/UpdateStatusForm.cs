using System;
using System.Drawing;
using System.Windows.Forms;
using midproject_winform.DL;

namespace midproject_winform
{
    public class UpdateStatusForm : Form
    {
        private int orderId;
        private OrderRepo orderRepo;
        private DriverRepo driverRepo;
        private Action onUpdated;

        public UpdateStatusForm(int orderId, OrderRepo orderRepo, DriverRepo driverRepo, Action onUpdated)
        {
            this.orderId = orderId;
            this.orderRepo = orderRepo;
            this.driverRepo = driverRepo;
            this.onUpdated = onUpdated;
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "Update Order Status";
            this.Size = new Size(380, 260);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = UITheme.DarkBg;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            var topBar = new Panel { Size = new Size(380, 4), Location = new Point(0, 0), BackColor = UITheme.Warning };

            var lbl = UITheme.CreateLabel($"Update Order #{orderId}", UITheme.FontHeading, UITheme.TextPrimary, new Size(340, 35), new Point(20, 18));
            lbl.BackColor = Color.Transparent;

            var lblStatus = UITheme.CreateLabel("New Status:", UITheme.FontSmall, UITheme.TextSecondary, new Size(200, 20), new Point(20, 68));
            lblStatus.BackColor = Color.Transparent;

            var cmb = new ComboBox
            {
                Size = new Size(320, 35), Location = new Point(20, 90),
                Font = UITheme.FontBody, BackColor = UITheme.InputBg,
                ForeColor = UITheme.TextPrimary, DropDownStyle = ComboBoxStyle.DropDownList, FlatStyle = FlatStyle.Flat
            };
            cmb.Items.AddRange(new[] { "Pending", "Confirmed", "Preparing", "On the Way", "Delivered", "Cancelled" });
            cmb.SelectedIndex = 0;

            var btnUpdate = UITheme.CreateButton("UPDATE STATUS", UITheme.Warning, Color.Black, new Size(320, 46), new Point(20, 148));
            btnUpdate.Click += (s, e) =>
            {
                string status = cmb.SelectedItem.ToString();
                orderRepo.UpdateStatus(orderId, status);
                if (status == "Delivered" || status == "Cancelled")
                {
                    // Driver free ho jata hai
                    // We'd need driver name from order, simplified here
                }
                MessageBox.Show($"✓  Order #{orderId} status updated to '{status}'", "Updated",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                onUpdated?.Invoke();
                this.Close();
            };

            this.Controls.AddRange(new Control[] { topBar, lbl, lblStatus, cmb, btnUpdate });
        }
    }
}
