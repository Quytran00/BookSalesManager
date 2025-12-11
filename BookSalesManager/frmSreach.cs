using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BookSalesManager
{
    public partial class frmSearch : Form
    {
        private readonly string connectionString =
            @"Data Source=QUYTRAN\MATERMOS;Initial Catalog=BooksManage;Integrated Security=True;";
        private DataTable invoiceTable;
        private int currentIndex = -1;

        public frmSearch()
        {
            InitializeComponent();
        }

        private void frmSearch_Load(object sender, EventArgs e)
        {
            FormatDataGridView();
            LoadComboBoxes();
            LoadInvoiceIDs();
            ClearSearchFields();
            lblStatus.Text = "Sẵn sàng tìm kiếm...";

            // TỰ ĐỘNG HIỆN TẤT CẢ HÓA ĐƠN KHI MỞ FORM
            SearchInvoices();
            Program.ApplySettingsToForm(this); // Áp dụng cả Theme + Font đúng cài đặt
        }

        private void FormatDataGridView()
        {
            dgvSearch.Columns.Clear();
            dgvSearch.AutoGenerateColumns = false;

            dgvSearch.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "InvoiceID",
                HeaderText = "Mã HĐ",
                DataPropertyName = "InvoiceID",
                Width = 80
            });
            dgvSearch.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CreatedDate",
                HeaderText = "Ngày lập",
                DataPropertyName = "CreatedDate",
                Width = 100,
                DefaultCellStyle = { Format = "dd/MM/yyyy" }
            });
            dgvSearch.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CustomerName",
                HeaderText = "Khách hàng",
                DataPropertyName = "CustomerName",
                Width = 180
            });
            dgvSearch.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "EmployeeName",
                HeaderText = "Nhân viên",
                DataPropertyName = "EmployeeName",
                Width = 150
            });
            dgvSearch.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "TotalAmount",
                HeaderText = "Tổng tiền",
                DataPropertyName = "TotalAmount",
                Width = 120,
                DefaultCellStyle = { Format = "N0" }
            });
        }

        private void LoadComboBoxes()
        {
            LoadComboBox(cboCustomerCode, "SELECT CustomerID, FullName FROM Customer ORDER BY CustomerID");
            LoadComboBox(cboEmployeeCode, "SELECT EmployeeID, FullName FROM Employee ORDER BY EmployeeID");

            // ĐỂ TRỐNG
            cboInvoiceCode.SelectedIndex = -1;
            cboCustomerCode.SelectedIndex = -1;
            cboEmployeeCode.SelectedIndex = -1;
        }

        private void LoadInvoiceIDs()
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = "SELECT InvoiceID FROM Invoice ORDER BY InvoiceID DESC";
                    using (var cmd = new SqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        var dt = new DataTable();
                        dt.Load(reader);
                        cboInvoiceCode.DisplayMember = "InvoiceID";
                        cboInvoiceCode.ValueMember = "InvoiceID";
                        cboInvoiceCode.DataSource = dt;
                        cboInvoiceCode.SelectedIndex = -1;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải mã HĐ: " + ex.Message);
            }
        }

        private void LoadComboBox(ComboBox cb, string sql)
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (var cmd = new SqlCommand(sql, conn))
                    using (var reader = cmd.ExecuteReader())
                    {
                        var dt = new DataTable();
                        dt.Load(reader);
                        if (dt.Rows.Count > 0)
                        {
                            cb.DisplayMember = dt.Columns[1].ColumnName;
                            cb.ValueMember = dt.Columns[0].ColumnName;
                            cb.DataSource = dt;
                            cb.SelectedIndex = -1;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi combo: " + ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            SearchInvoices();
        }

        private void SearchInvoices()
        {
            string sql = @"
                SELECT i.InvoiceID, i.CreatedDate,
                       ISNULL(c.FullName, N'Khách lẻ') AS CustomerName,
                       ISNULL(e.FullName, N'Nhân viên') AS EmployeeName,
                       ISNULL(SUM(d.Quantity * p.UnitPrice), 0) AS TotalAmount
                FROM Invoice i
                LEFT JOIN Customer c ON i.CustomerID = c.CustomerID
                LEFT JOIN Employee e ON i.EmployeeID = e.EmployeeID
                LEFT JOIN InvoiceDetail d ON i.InvoiceID = d.InvoiceID
                LEFT JOIN Product p ON d.ProductID = p.ProductID
                WHERE 1=1";

            using (var conn = new SqlConnection(connectionString))
            using (var cmd = new SqlCommand(sql, conn))
            {
                if (cboInvoiceCode.SelectedValue != null)
                {
                    sql += " AND i.InvoiceID = @inv";
                    cmd.Parameters.AddWithValue("@inv", cboInvoiceCode.SelectedValue);
                }
                if (cboCustomerCode.SelectedValue != null)
                {
                    sql += " AND i.CustomerID = @cus";
                    cmd.Parameters.AddWithValue("@cus", cboCustomerCode.SelectedValue);
                }
                if (cboEmployeeCode.SelectedValue != null)
                {
                    sql += " AND i.EmployeeID = @emp";
                    cmd.Parameters.AddWithValue("@emp", cboEmployeeCode.SelectedValue);
                }

                sql += " GROUP BY i.InvoiceID, i.CreatedDate, c.FullName, e.FullName ORDER BY i.InvoiceID DESC";
                cmd.CommandText = sql;

                try
                {
                    conn.Open();
                    using (var adapter = new SqlDataAdapter(cmd))
                    {
                        invoiceTable = new DataTable();
                        adapter.Fill(invoiceTable);
                        dgvSearch.DataSource = invoiceTable;

                        currentIndex = invoiceTable.Rows.Count > 0 ? 0 : -1;
                        if (currentIndex >= 0)
                        {
                            dgvSearch.ClearSelection();
                            dgvSearch.Rows[currentIndex].Selected = true;
                            dgvSearch.FirstDisplayedScrollingRowIndex = currentIndex;
                        }

                        lblStatus.Text = $"Tìm thấy {invoiceTable.Rows.Count} hóa đơn.";
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi tìm kiếm: " + ex.Message);
                }
            }
        }

        private void btnFindAgain_Click(object sender, EventArgs e)
        {
            if (invoiceTable == null || invoiceTable.Rows.Count == 0) return;
            currentIndex = (currentIndex + 1) % invoiceTable.Rows.Count;
            dgvSearch.ClearSelection();
            dgvSearch.Rows[currentIndex].Selected = true;
            dgvSearch.CurrentCell = dgvSearch.Rows[currentIndex].Cells[0];
            dgvSearch.FirstDisplayedScrollingRowIndex = currentIndex;
            lblStatus.Text = $"Đang xem {currentIndex + 1}/{invoiceTable.Rows.Count}";
        }

        // DOUBLE CLICK → HIỆN CHI TIẾT SẢN PHẨM TRONG HÓA ĐƠN
        private void dgvSearch_DoubleClick(object sender, EventArgs e)
        {
            if (dgvSearch.CurrentRow?.Index >= 0)
            {
                string invoiceID = dgvSearch.CurrentRow.Cells["InvoiceID"].Value.ToString();
                ShowInvoiceDetail(invoiceID);
            }
        }

        private void ShowInvoiceDetail(string invoiceID)
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"
                        SELECT p.ProductID, p.ProductName, d.Quantity, p.UnitPrice, (d.Quantity * p.UnitPrice) AS Total
                        FROM InvoiceDetail d
                        JOIN Product p ON d.ProductID = p.ProductID
                        WHERE d.InvoiceID = @id";

                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", invoiceID);
                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            var dt = new DataTable();
                            adapter.Fill(dt);

                            if (dt.Rows.Count == 0)
                            {
                                MessageBox.Show("Không có sản phẩm nào trong hóa đơn này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                return;
                            }

                            var detailForm = new Form
                            {
                                Text = $"Chi tiết hóa đơn: {invoiceID}",
                                Size = new System.Drawing.Size(700, 400),
                                StartPosition = FormStartPosition.CenterParent
                            };

                            var dgv = new DataGridView
                            {
                                Dock = DockStyle.Fill,
                                AutoGenerateColumns = false,
                                DataSource = dt
                            };

                            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductID", HeaderText = "Mã SP", DataPropertyName = "ProductID", Width = 80 });
                            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "ProductName", HeaderText = "Tên sản phẩm", DataPropertyName = "ProductName", Width = 200 });
                            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Quantity", HeaderText = "SL", DataPropertyName = "Quantity", Width = 60 });
                            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "UnitPrice", HeaderText = "Đơn giá", DataPropertyName = "UnitPrice", Width = 100, DefaultCellStyle = { Format = "N0" } });
                            dgv.Columns.Add(new DataGridViewTextBoxColumn { Name = "Total", HeaderText = "Thành tiền", DataPropertyName = "Total", Width = 120, DefaultCellStyle = { Format = "N0" } });

                            detailForm.Controls.Add(dgv);
                            detailForm.ShowDialog();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void ClearSearchFields()
        {
            cboInvoiceCode.SelectedIndex = -1;
            cboCustomerCode.SelectedIndex = -1;
            cboEmployeeCode.SelectedIndex = -1;
        }
    }
}