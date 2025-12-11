using System;
using System.Drawing;
using System.Windows.Forms;

namespace BookSalesManager
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.ApplicationExit += (s, e) => Environment.Exit(0);

            try
            {
                var loginForm = new frmLogin();
                Application.Run(loginForm);

                if (Application.OpenForms.Count > 0)
                    ApplySettings();
            }
            finally
            {
                Environment.Exit(0);
            }
        }

        public static void ApplySettings()
        {
            foreach (Form form in Application.OpenForms)
                ApplyThemeAndFont(form);
        }

        public static void ApplySettingsToForm(Form form)
        {
            ApplyThemeAndFont(form);
        }

        private static void ApplyThemeAndFont(Form form)
        {
            // Font
            float size;
            switch (Properties.Settings.Default.FontSize)
            {
                case 0: size = 8f; break;
                case 1: size = 10f; break;
                case 2: size = 12f; break;
                default: size = 10f; break;
            }
            form.Font = new Font(form.Font.FontFamily, size, form.Font.Style);

            // Theme
            if (Properties.Settings.Default.Theme == 1)
                ApplyDarkTheme(form);
            else
                ApplyLightTheme(form); // ← MÀU GỐC InactiveCaption
        }

        public static void ApplyDarkTheme(Control parent)
        {
            parent.BackColor = Color.FromArgb(30, 30, 30);
            parent.ForeColor = Color.White;

            foreach (Control c in parent.Controls)
            {
                if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Flat;
                    btn.BackColor = Color.FromArgb(70, 70, 70);
                    btn.ForeColor = Color.White;
                    btn.FlatAppearance.BorderColor = Color.Gray;
                }
                else if (c is TextBox || c is ComboBox || c is ListBox || c is DataGridView)
                {
                    c.BackColor = Color.FromArgb(50, 50, 50);
                    c.ForeColor = Color.White;
                }
                else if (c is Label || c is GroupBox || c is CheckBox || c is RadioButton)
                {
                    c.ForeColor = Color.LightGray;
                }
                else if (c is Panel || c is TabControl || c is TabPage)
                {
                    c.BackColor = Color.FromArgb(40, 40, 40);
                    c.ForeColor = Color.White;
                }

                if (c.HasChildren)
                    ApplyDarkTheme(c);
            }
        }

        // LIGHT MODE – DÙNG MÀU GỐC InactiveCaption (xám nhạt)
        public static void ApplyLightTheme(Control parent)
        {
            // MÀU NỀN GỐC CỦA BẠN
            parent.BackColor = SystemColors.InactiveCaption;
            parent.ForeColor = SystemColors.ControlText; // Chữ đen chuẩn

            foreach (Control c in parent.Controls)
            {
                if (c is Button btn)
                {
                    btn.FlatStyle = FlatStyle.Standard;
                    btn.UseVisualStyleBackColor = true;
                    btn.ForeColor = SystemColors.ControlText;
                }
                else if (c is TextBox || c is ComboBox || c is ListBox || c is DataGridView)
                {
                    c.BackColor = Color.White;
                    c.ForeColor = Color.Black;
                }
                else if (c is Label || c is GroupBox || c is CheckBox || c is RadioButton)
                {
                    c.ForeColor = SystemColors.ControlText;
                }
                else if (c is Panel || c is TabControl || c is TabPage)
                {
                    // Panel và Tab giữ màu gốc như form
                    c.BackColor = SystemColors.InactiveCaption;
                    c.ForeColor = SystemColors.ControlText;
                }

                if (c.HasChildren)
                    ApplyLightTheme(c);
            }
        }
    }
}