using System;
using System.Drawing;
using System.Windows.Forms;

namespace BookSalesManager
{
    public partial class frmSetting : Form
    {
        public frmSetting()
        {
            InitializeComponent();
        }

        private void frmSetting_Load(object sender, EventArgs e)
        {
            cboTheme.SelectedIndex = Properties.Settings.Default.Theme;
            cboFontSize.SelectedIndex = Properties.Settings.Default.FontSize;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Properties.Settings.Default.Theme = cboTheme.SelectedIndex;
            Properties.Settings.Default.FontSize = cboFontSize.SelectedIndex;
            Properties.Settings.Default.Save();

            // ÁP DỤNG NGAY
            Program.ApplySettings();  // Giờ gọi được vì đã public

            MessageBox.Show("Settings applied!", "Success",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmSetting_Load_1(object sender, EventArgs e)
        {
            Program.ApplySettingsToForm(this); // Áp dụng cả Theme + Font đúng cài đặt
        }
    }
}