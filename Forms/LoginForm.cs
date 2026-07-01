using System;
using System.Drawing;
using System.Windows.Forms;
using midproject_winform.DL;

namespace midproject_winform
{
    public class LoginForm : Form
    {
        private TextBox txtEmail, txtPassword;
        private Label lblError;
        private CustomerRepo repo = new CustomerRepo();

        public LoginForm()
        {
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "FoodExpress — Login";
            this.Size = new Size(900, 580);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = UITheme.DarkBg;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Left panel - branding
            var leftPanel = new Panel
            {
                Size = new Size(400, 580),
                Location = new Point(0, 0),
                BackColor = Color.FromArgb(25, 25, 35)
            };

            // Orange accent bar
            var accentBar = new Panel
            {
                Size = new Size(6, 580),
                Location = new Point(394, 0),
                BackColor = UITheme.Accent
            };

            var lblBrand = new Label
            {
                Text = "🍔",
                Font = new Font("Segoe UI Emoji", 52),
                ForeColor = UITheme.Accent,
                Size = new Size(380, 80),
                Location = new Point(10, 100),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            var lblAppName = new Label
            {
                Text = "FoodExpress",
                Font = new Font("Segoe UI", 28, FontStyle.Bold),
                ForeColor = UITheme.TextPrimary,
                Size = new Size(380, 45),
                Location = new Point(10, 190),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            var lblTagline = new Label
            {
                Text = "Delicious food delivered fast",
                Font = new Font("Segoe UI", 12),
                ForeColor = UITheme.TextSecondary,
                Size = new Size(380, 30),
                Location = new Point(10, 238),
                TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.Transparent
            };

            var lblFeatures = new Label
            {
                Text = "✓  Browse Restaurants\r\n✓  View Menus & Place Orders\r\n✓  Real-Time Delivery Tracking\r\n✓  Order History & Bills\r\n✓  24/7 Customer Support",
                Font = new Font("Segoe UI", 10),
                ForeColor = UITheme.TextSecondary,
                Size = new Size(340, 130),
                Location = new Point(30, 310),
                BackColor = Color.Transparent
            };

            leftPanel.Controls.AddRange(new Control[] { lblBrand, lblAppName, lblTagline, lblFeatures });

            // Right panel - login form
            var rightPanel = new Panel
            {
                Size = new Size(494, 580),
                Location = new Point(406, 0),
                BackColor = UITheme.DarkBg
            };

            var lblWelcome = new Label
            {
                Text = "Welcome Back!",
                Font = new Font("Segoe UI", 22, FontStyle.Bold),
                ForeColor = UITheme.TextPrimary,
                Size = new Size(420, 40),
                Location = new Point(37, 80),
                BackColor = Color.Transparent
            };

            var lblSub = new Label
            {
                Text = "Sign in to your customer account",
                Font = UITheme.FontBody,
                ForeColor = UITheme.TextSecondary,
                Size = new Size(420, 25),
                Location = new Point(37, 122),
                BackColor = Color.Transparent
            };

            // Email
            var lblEmail = UITheme.CreateLabel("Email Address", UITheme.FontSmall, UITheme.TextSecondary,
                new Size(200, 20), new Point(37, 175));
            lblEmail.BackColor = Color.Transparent;
            txtEmail = UITheme.CreateInput("", new Size(400, 38), new Point(37, 198));

            // Password
            var lblPass = UITheme.CreateLabel("Password", UITheme.FontSmall, UITheme.TextSecondary,
                new Size(200, 20), new Point(37, 252));
            lblPass.BackColor = Color.Transparent;
            txtPassword = UITheme.CreateInput("", new Size(400, 38), new Point(37, 275), true);

            // Error label
            lblError = new Label
            {
                Text = "",
                Font = UITheme.FontSmall,
                ForeColor = UITheme.Danger,
                Size = new Size(400, 22),
                Location = new Point(37, 318),
                BackColor = Color.Transparent
            };

            // Login button
            var btnLogin = UITheme.CreateButton("LOGIN", UITheme.Accent, Color.Black,
                new Size(400, 48), new Point(37, 345));
            btnLogin.Click += BtnLogin_Click;

            // Divider
            var lblOr = new Label
            {
                Text = "───────────────  OR  ───────────────",
                Font = new Font("Segoe UI", 8),
                ForeColor = UITheme.TextMuted,
                Size = new Size(400, 22),
                Location = new Point(37, 408),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter
            };

            // Register button
            var btnRegister = UITheme.CreateButton("CREATE NEW ACCOUNT", UITheme.InputBg, UITheme.Accent,
                new Size(400, 44), new Point(37, 432));
            btnRegister.FlatAppearance.BorderColor = UITheme.Accent;
            btnRegister.FlatAppearance.BorderSize = 1;
            btnRegister.Click += (s, e) =>
            {
                new RegisterForm().ShowDialog();
            };

            // Admin link
            var lblAdmin = new Label
            {
                Text = "Admin Login →",
                Font = new Font("Segoe UI", 9, FontStyle.Underline),
                ForeColor = UITheme.TextMuted,
                Size = new Size(400, 22),
                Location = new Point(37, 492),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            lblAdmin.Click += (s, e) =>
            {
                new AdminLoginForm().ShowDialog();
            };

            rightPanel.Controls.AddRange(new Control[] {
                lblWelcome, lblSub, lblEmail, txtEmail, lblPass, txtPassword,
                lblError, btnLogin, lblOr, btnRegister, lblAdmin
            });

            this.Controls.AddRange(new Control[] { leftPanel, accentBar, rightPanel });
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "⚠  Please enter email and password.";
                return;
            }
            int id = repo.Login(txtEmail.Text.Trim(), txtPassword.Text);
            if (id > 0)
            {
                this.Hide();
                new CustomerPanelForm(id).ShowDialog();
                this.Show();
                txtEmail.Clear(); txtPassword.Clear(); lblError.Text = "";
            }
            else
            {
                lblError.Text = "✗  Invalid email or password.";
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}
