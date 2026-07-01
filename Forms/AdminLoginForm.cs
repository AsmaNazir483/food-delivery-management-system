using System;
using System.Drawing;
using System.Windows.Forms;

namespace midproject_winform
{
    public class AdminLoginForm : Form
    {
        public AdminLoginForm()
        {
            this.Text = "Admin Login";
            this.Size = new Size(420, 320);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = UITheme.DarkBg;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            var topBar = new Panel { Size = new Size(420, 4), Location = new Point(0, 0), BackColor = UITheme.Danger };

            var lbl = UITheme.CreateLabel("🔐  Admin Panel", new Font("Segoe UI", 18, FontStyle.Bold), UITheme.TextPrimary,
                new Size(380, 40), new Point(20, 20));
            lbl.BackColor = Color.Transparent;

            var lblU = UITheme.CreateLabel("Username", UITheme.FontSmall, UITheme.TextSecondary, new Size(200, 20), new Point(30, 80));
            lblU.BackColor = Color.Transparent;
            var txtUser = UITheme.CreateInput("", new Size(350, 38), new Point(30, 102));

            var lblP = UITheme.CreateLabel("Password", UITheme.FontSmall, UITheme.TextSecondary, new Size(200, 20), new Point(30, 150));
            lblP.BackColor = Color.Transparent;
            var txtPass = UITheme.CreateInput("", new Size(350, 38), new Point(30, 172), true);

            var lblErr = new Label { Text = "", Font = UITheme.FontSmall, ForeColor = UITheme.Danger, Size = new Size(350, 20), Location = new Point(30, 215), BackColor = Color.Transparent };

            var btn = UITheme.CreateButton("LOGIN AS ADMIN", UITheme.Danger, Color.White, new Size(350, 46), new Point(30, 238));
            btn.Click += (s, e) =>
            {
                if (txtUser.Text == "admin" && txtPass.Text == "admin123")
                {
                    this.Hide();
                    new MainForm().ShowDialog();
                    this.Show();
                }
                else lblErr.Text = "✗  Invalid admin credentials.";
            };

            this.Controls.AddRange(new Control[] { topBar, lbl, lblU, txtUser, lblP, txtPass, lblErr, btn });
        }
    }
}
