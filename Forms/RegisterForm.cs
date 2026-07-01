using System;
using System.Drawing;
using System.Windows.Forms;
using midproject_winform.DL;

namespace midproject_winform
{
    public class RegisterForm : Form
    {
        private TextBox txtName, txtEmail, txtPhone, txtAddress, txtPassword, txtConfirm;
        private Label lblError;
        private CustomerRepo repo = new CustomerRepo();

        public RegisterForm()
        {
            SetupUI();
        }

        private void SetupUI()
        {
            this.Text = "FoodExpress — Create Account";
            this.Size = new Size(520, 680);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = UITheme.DarkBg;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Top accent bar
            var topBar = new Panel
            {
                Size = new Size(520, 5),
                Location = new Point(0, 0),
                BackColor = UITheme.Accent
            };

            // Header
            var lblIcon = new Label
            {
                Text = "🍔",
                Font = new Font("Segoe UI Emoji", 28),
                ForeColor = UITheme.Accent,
                Size = new Size(60, 50),
                Location = new Point(30, 25),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleLeft
            };

            var lblTitle = new Label
            {
                Text = "Create Account",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = UITheme.TextPrimary,
                Size = new Size(350, 35),
                Location = new Point(95, 30),
                BackColor = Color.Transparent
            };

            var lblSub = new Label
            {
                Text = "Fill in your details to get started",
                Font = UITheme.FontBody,
                ForeColor = UITheme.TextSecondary,
                Size = new Size(380, 22),
                Location = new Point(95, 65),
                BackColor = Color.Transparent
            };

            int startY = 110;
            int gap = 68;

            // Full Name
            AddFieldLabel("Full Name", new Point(30, startY));
            txtName = UITheme.CreateInput("", new Size(440, 38), new Point(30, startY + 22));

            // Email
            AddFieldLabel("Email Address", new Point(30, startY + gap));
            txtEmail = UITheme.CreateInput("", new Size(440, 38), new Point(30, startY + gap + 22));

            // Phone
            AddFieldLabel("Phone Number", new Point(30, startY + gap * 2));
            txtPhone = UITheme.CreateInput("", new Size(440, 38), new Point(30, startY + gap * 2 + 22));

            // Address
            AddFieldLabel("Delivery Address", new Point(30, startY + gap * 3));
            txtAddress = UITheme.CreateInput("", new Size(440, 60), new Point(30, startY + gap * 3 + 22));
            txtAddress.Multiline = true;

            // Password
            AddFieldLabel("Password", new Point(30, startY + gap * 4 + 22));
            txtPassword = UITheme.CreateInput("", new Size(213, 38), new Point(30, startY + gap * 4 + 44), true);

            // Confirm Password
            AddFieldLabel("Confirm Password", new Point(257, startY + gap * 4 + 22));
            txtConfirm = UITheme.CreateInput("", new Size(213, 38), new Point(257, startY + gap * 4 + 44), true);

            // Error
            lblError = new Label
            {
                Text = "",
                Font = UITheme.FontSmall,
                ForeColor = UITheme.Danger,
                Size = new Size(440, 22),
                Location = new Point(30, startY + gap * 5 + 48),
                BackColor = Color.Transparent
            };

            // Register button
            var btnReg = UITheme.CreateButton("CREATE MY ACCOUNT", UITheme.Accent, Color.Black,
                new Size(440, 50), new Point(30, startY + gap * 5 + 72));
            btnReg.Click += BtnRegister_Click;

            // Back to login
            var lblBack = new Label
            {
                Text = "Already have an account? Login →",
                Font = new Font("Segoe UI", 9, FontStyle.Underline),
                ForeColor = UITheme.TextMuted,
                Size = new Size(440, 22),
                Location = new Point(30, startY + gap * 5 + 132),
                BackColor = Color.Transparent,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand
            };
            lblBack.Click += (s, e) => this.Close();

            this.Controls.AddRange(new Control[] {
                topBar, lblIcon, lblTitle, lblSub,
                txtName, txtEmail, txtPhone, txtAddress, txtPassword, txtConfirm,
                lblError, btnReg, lblBack
            });
        }

        private void AddFieldLabel(string text, Point loc)
        {
            var lbl = new Label
            {
                Text = text,
                Font = UITheme.FontSmall,
                ForeColor = UITheme.TextSecondary,
                Size = new Size(300, 20),
                Location = loc,
                BackColor = Color.Transparent
            };
            this.Controls.Add(lbl);
        }

        private void BtnRegister_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text) || string.IsNullOrWhiteSpace(txtEmail.Text) ||
                string.IsNullOrWhiteSpace(txtPhone.Text) || string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                lblError.Text = "⚠  All fields are required."; return;
            }
            if (txtPassword.Text != txtConfirm.Text)
            {
                lblError.Text = "✗  Passwords do not match."; return;
            }
            if (txtPassword.Text.Length < 6)
            {
                lblError.Text = "✗  Password must be at least 6 characters."; return;
            }
            if (!txtEmail.Text.Contains("@"))
            {
                lblError.Text = "✗  Please enter a valid email address."; return;
            }
            if (repo.EmailExists(txtEmail.Text.Trim()))
            {
                lblError.Text = "✗  Email already registered. Please login."; return;
            }

            bool ok = repo.Register(txtName.Text.Trim(), txtPhone.Text.Trim(),
                txtAddress.Text.Trim(), txtEmail.Text.Trim(), txtPassword.Text);

            if (ok)
            {
                MessageBox.Show("✓  Account created successfully!\nYou can now login.", "Registration Successful",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                lblError.Text = "✗  Registration failed. Please try again.";
            }
        }
    }
}
