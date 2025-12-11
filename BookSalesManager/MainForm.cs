using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookSalesManager
{
  
    public partial class MainForm : Form
    {
        // Biến lưu role
        private string _userRole = "";

        // Constructor mặc định (giữ lại)
        public MainForm()
        {
            InitializeComponent();
        }

        // Constructor nhận role (được gọi từ frmLogin)
        public MainForm(string role) : this()
        {
            _userRole = role;
            ApplyRolePermission(); // Ẩn nút nếu cần
        }

        // ẨN NÚT QUẢN LÝ NHÂN VIÊN NẾU KHÔNG PHẢI ADMIN
        private void ApplyRolePermission()
        {
            if (_userRole != "Admin")
            {
                btnStaff.Visible = false;  // Ẩn nút Staff
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnStaff_Click(object sender, EventArgs e)
        {
            frmEmployee frm = new frmEmployee();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void btnCustomer_Click(object sender, EventArgs e)
        {
            frmCustomer frm = new frmCustomer();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void btnProduct_Click(object sender, EventArgs e)
        {
            FrmProductManagement frm = new FrmProductManagement();
            this.Hide();
            frm.ShowDialog();
            this.Show(); // Thêm Show() nếu cần
        }

        private void btnBill_Click(object sender, EventArgs e)
        {
            frmProduct frm = new frmProduct();
            this.Hide();
            frm.ShowDialog();
            this.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmSetting frm = new frmSetting();
            this.Hide();
            frm.ShowDialog();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            Program.ApplySettingsToForm(this); // Áp dụng cả Theme + Font đúng cài đặt
        }
    }

}