using System;
using System.Drawing;
using System.Windows.Forms;

namespace midproject_winform
{
    /// <summary>
    /// Centralized UI theme - Orange & Dark color palette
    /// </summary>
    public static class UITheme
    {
        // Colors
        public static readonly Color DarkBg       = Color.FromArgb(15, 15, 20);
        public static readonly Color CardBg        = Color.FromArgb(25, 25, 35);
        public static readonly Color SidebarBg     = Color.FromArgb(20, 20, 28);
        public static readonly Color InputBg       = Color.FromArgb(35, 35, 48);
        public static readonly Color Accent        = Color.FromArgb(255, 140, 0);      // Orange
        public static readonly Color AccentLight   = Color.FromArgb(255, 170, 50);
        public static readonly Color AccentDark    = Color.FromArgb(200, 100, 0);
        public static readonly Color TextPrimary   = Color.FromArgb(240, 240, 245);
        public static readonly Color TextSecondary = Color.FromArgb(160, 160, 180);
        public static readonly Color TextMuted     = Color.FromArgb(100, 100, 120);
        public static readonly Color Success       = Color.FromArgb(46, 204, 113);
        public static readonly Color Warning       = Color.FromArgb(241, 196, 15);
        public static readonly Color Danger        = Color.FromArgb(231, 76, 60);
        public static readonly Color Info          = Color.FromArgb(52, 152, 219);
        public static readonly Color BorderColor   = Color.FromArgb(50, 50, 65);

        // Fonts
        public static readonly Font FontTitle    = new Font("Segoe UI", 20, FontStyle.Bold);
        public static readonly Font FontHeading  = new Font("Segoe UI", 14, FontStyle.Bold);
        public static readonly Font FontSubhead  = new Font("Segoe UI", 11, FontStyle.Bold);
        public static readonly Font FontBody     = new Font("Segoe UI", 10);
        public static readonly Font FontSmall    = new Font("Segoe UI", 9);
        public static readonly Font FontInput    = new Font("Segoe UI", 11);
        public static readonly Font FontBtn      = new Font("Segoe UI", 11, FontStyle.Bold);
        public static readonly Font FontBtnSm    = new Font("Segoe UI", 10, FontStyle.Bold);
        public static readonly Font FontNav      = new Font("Segoe UI", 10, FontStyle.Bold);
        public static readonly Font FontSidebar  = new Font("Segoe UI Semibold", 10);

        public static Button CreateButton(string text, Color back, Color fore, Size size, Point loc)
        {
            var btn = new Button
            {
                Text = text,
                Size = size,
                Location = loc,
                Font = FontBtn,
                BackColor = back,
                ForeColor = fore,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = ControlPaint.Light(back, 0.1f);
            return btn;
        }

        public static TextBox CreateInput(string placeholder, Size size, Point loc, bool password = false)
        {
            var txt = new TextBox
            {
                Size = size,
                Location = loc,
                Font = FontInput,
                BackColor = InputBg,
                ForeColor = TextPrimary,
                BorderStyle = BorderStyle.FixedSingle,
                PasswordChar = password ? '●' : '\0'
            };
            return txt;
        }

        public static Label CreateLabel(string text, Font font, Color color, Size size, Point loc,
            ContentAlignment align = ContentAlignment.MiddleLeft)
        {
            return new Label
            {
                Text = text, Font = font, ForeColor = color,
                Size = size, Location = loc, TextAlign = align,
                BackColor = Color.Transparent
            };
        }

        public static Panel CreateCard(Size size, Point loc, Color? bg = null)
        {
            return new Panel
            {
                Size = size,
                Location = loc,
                BackColor = bg ?? CardBg,
                BorderStyle = BorderStyle.None
            };
        }
    }
}
