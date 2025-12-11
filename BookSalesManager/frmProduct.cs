using System;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookSalesManager
{
    public partial class frmProduct : Form
    {
        private readonly string connectionString =
            @"Data Source=QUYTRAN\MATERMOS;Initial Catalog=BooksManage;Integrated Security=True;TrustServerCertificate=True;";

        private DataTable cart;
        private bool isLoading = false;
        private bool isUpdating = false;
        private bool isAdding = false;

        public frmProduct()
        {
            InitializeComponent();
        }

        //=========================================================
        // FORM LOAD
        //=========================================================
        private async void frmProduct_Load(object sender, EventArgs e)
        {
            isLoading = true;

            // Tạo bảng giỏ hàng
            cart = new DataTable();
            cart.Columns.Add("ProductID", typeof(string));
            cart.Columns.Add("ProductName", typeof(string));
            cart.Columns.Add("UnitPrice", typeof(decimal));
            cart.Columns.Add("Quantity", typeof(int));
            cart.Columns.Add("IntoMoney", typeof(decimal));

            dgvCart.DataSource = cart;
            dgvCart.AutoGenerateColumns = true;
            FormatGrid();

            dtpSaleDate.Value = DateTime.Today;

            // Gắn sự kiện
            cboSearchInvoice.SelectedIndexChanged += cboSearchInvoice_SelectedIndexChanged;
            cboCustomerID.SelectedIndexChanged += cboCustomerID_SelectedIndexChanged;
            cboEmployeeID.SelectedIndexChanged += cboEmployeeID_SelectedIndexChanged;
            cboProductID.SelectedIndexChanged += cboProductID_SelectedIndexChanged;
            txtQuantity.TextChanged += txtQuantity_TextChanged;

            // Load dữ liệu
            await LoadAllDataAsync();

            // Auto chọn dòng đầu tiên
            AutoSelectDefault();

            // Auto fill dữ liệu lần đầu
            AutoCallHandlers();

            isLoading = false;
        }

        private void AutoSelectDefault()
        {
            if (cboCustomerID.Items.Count > 0) cboCustomerID.SelectedIndex = 0;
            if (cboEmployeeID.Items.Count > 0) cboEmployeeID.SelectedIndex = 0;
            if (cboProductID.Items.Count > 0) cboProductID.SelectedIndex = 0;
        }

        private void AutoCallHandlers()
        {
            cboCustomerID_SelectedIndexChanged(null, null);
            cboEmployeeID_SelectedIndexChanged(null, null);
            cboProductID_SelectedIndexChanged(null, null);
        }

        //=========================================================
        // FORMAT DGV
        //=========================================================
        private void FormatGrid()
        {
            if (dgvCart.Columns["ProductID"] != null) dgvCart.Columns["ProductID"].HeaderText = "Mã SP";
            if (dgvCart.Columns["ProductName"] != null) dgvCart.Columns["ProductName"].HeaderText = "Tên SP";
            if (dgvCart.Columns["UnitPrice"] != null)
            {
                dgvCart.Columns["UnitPrice"].HeaderText = "Đơn Giá";
                dgvCart.Columns["UnitPrice"].DefaultCellStyle.Format = "N0";
            }
            if (dgvCart.Columns["Quantity"] != null) dgvCart.Columns["Quantity"].HeaderText = "SL";
            if (dgvCart.Columns["IntoMoney"] != null)
            {
                dgvCart.Columns["IntoMoney"].HeaderText = "Thành Tiền";
                dgvCart.Columns["IntoMoney"].DefaultCellStyle.Format = "N0";
            }
        }

        //=========================================================
        // LOAD DỮ LIỆU
        //=========================================================
        private async Task LoadAllDataAsync()
        {
            await LoadComboBox(cboCustomerID, "SELECT CustomerID FROM Customer");
            await LoadComboBox(cboEmployeeID, "SELECT EmployeeID FROM Employee");
            await LoadComboBox(cboProductID, "SELECT ProductID FROM Product");
            await LoadInvoiceListAsync();
        }

        private async Task LoadComboBox(ComboBox cbo, string sql)
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(sql, conn);

                await Task.Run(() => da.Fill(dt));

                cbo.DataSource = dt;
                cbo.DisplayMember = dt.Columns[0].ColumnName;
                cbo.ValueMember = dt.Columns[0].ColumnName;
            }
        }

        private async Task LoadInvoiceListAsync()
        {
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT InvoiceID FROM Invoice ORDER BY InvoiceID DESC", conn);

                await Task.Run(() => da.Fill(dt));

                cboSearchInvoice.DataSource = dt;
                cboSearchInvoice.DisplayMember = "InvoiceID";
                cboSearchInvoice.ValueMember = "InvoiceID";
            }
        }
        //=========================================================
        // COMBOBOX AUTO FILL
        //=========================================================
        private void cboCustomerID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading || cboCustomerID.SelectedIndex < 0) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT FullName, Address, Phone FROM Customer WHERE CustomerID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", cboCustomerID.SelectedValue);
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                txtCustomerName.Text = rd["FullName"]?.ToString() ?? "";
                                txtAddress.Text = rd["Address"]?.ToString() ?? "";
                                txtPhone.Text = rd["Phone"]?.ToString() ?? "";
                            }
                            else
                            {
                                txtCustomerName.Text = "";
                                txtAddress.Text = "";
                                txtPhone.Text = "";
                            }
                        }
                    }
                }
            }
            catch
            {
                // Không show lỗi để UI không bị khó chịu, bạn có thể log nếu cần
            }
        }

        private void cboEmployeeID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading || cboEmployeeID.SelectedIndex < 0) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT FullName FROM Employee WHERE EmployeeID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", cboEmployeeID.SelectedValue);
                        var val = cmd.ExecuteScalar();
                        txtEmployeeName.Text = val?.ToString() ?? "";
                    }
                }
            }
            catch { }
        }

        private void cboProductID_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading || cboProductID.SelectedIndex < 0) return;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlCommand cmd = new SqlCommand(
                        "SELECT ProductName, UnitPrice FROM Product WHERE ProductID=@id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", cboProductID.SelectedValue);
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                txtProductName.Text = rd["ProductName"]?.ToString() ?? "";

                                if (decimal.TryParse(rd["UnitPrice"]?.ToString(), out decimal u))
                                    txtUnitPrice.Text = u.ToString("N0");
                                else
                                    txtUnitPrice.Text = "0";

                                // Reset quantity/into money safely
                                isUpdating = true;
                                txtQuantity.Text = "";
                                txtIntoMoney.Text = "0";
                                isUpdating = false;
                            }
                            else
                            {
                                txtProductName.Text = "";
                                txtUnitPrice.Text = "0";
                            }
                        }
                    }
                }
            }
            catch { }
        }

        //=========================================================
        // TÍNH TIỀN (TextChanged)
        //=========================================================
        private void txtQuantity_TextChanged(object sender, EventArgs e)
        {
            if (isUpdating || isLoading) return;

            // clear hoặc không hợp lệ -> show 0
            if (string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                txtIntoMoney.Text = "0";
                return;
            }

            if (!decimal.TryParse(txtUnitPrice.Text.Replace(",", ""), out decimal price))
            {
                txtIntoMoney.Text = "0";
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                txtIntoMoney.Text = "0";
                return;
            }

            decimal total = price * qty;
            txtIntoMoney.Text = total.ToString("N0");
        }

        //=========================================================
        // THÊM SẢN PHẨM
        //=========================================================
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (isAdding) return;
            isAdding = true;

            try
            {
                if (cboProductID.SelectedIndex < 0)
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm!", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
                {
                    MessageBox.Show("Số lượng phải lớn hơn 0!", "Số lượng không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtQuantity.Focus();
                    return;
                }

                if (!decimal.TryParse(txtUnitPrice.Text.Replace(",", ""), out decimal price))
                {
                    MessageBox.Show("Đơn giá không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string id = cboProductID.SelectedValue.ToString();
                string name = txtProductName.Text;
                decimal amount = price * qty;

                // nếu đã có thì cộng dồn
                var existing = cart.Select($"ProductID = '{id.Replace("'", "''")}'");
                if (existing.Length > 0)
                {
                    existing[0]["Quantity"] = (int)existing[0]["Quantity"] + qty;
                    existing[0]["IntoMoney"] = (decimal)existing[0]["IntoMoney"] + amount;
                }
                else
                {
                    cart.Rows.Add(id, name, price, qty, amount);
                }

                // Reset input safely
                isUpdating = true;
                txtQuantity.Text = "";
                txtIntoMoney.Text = "0";
                isUpdating = false;

                // refresh grid
                dgvCart.Refresh();
            }
            finally
            {
                isAdding = false;
            }
        }

        //=========================================================
        // SỬA DÒNG
        //=========================================================
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng cần sửa!", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out int qty) || qty <= 0)
            {
                MessageBox.Show("Số lượng phải lớn hơn 0!", "Số lượng không hợp lệ", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtQuantity.Focus();
                return;
            }

            int idx = dgvCart.CurrentRow.Index;
            decimal price = (decimal)cart.Rows[idx]["UnitPrice"];
            cart.Rows[idx]["Quantity"] = qty;
            cart.Rows[idx]["IntoMoney"] = price * qty;

            isUpdating = true;
            txtQuantity.Text = "";
            txtIntoMoney.Text = "0";
            isUpdating = false;

            MessageBox.Show("Đã cập nhật số lượng.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //=========================================================
        // XÓA DÒNG
        //=========================================================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvCart.CurrentRow == null)
            {
                MessageBox.Show("Vui lòng chọn dòng để xóa!", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string prodName = dgvCart.CurrentRow.Cells["ProductName"].Value?.ToString() ?? "";
            if (MessageBox.Show($"Bạn có chắc muốn xóa \"{prodName}\" khỏi giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                cart.Rows.RemoveAt(dgvCart.CurrentRow.Index);

                isUpdating = true;
                txtQuantity.Text = "";
                txtIntoMoney.Text = "0";
                isUpdating = false;
            }
        }

        //=========================================================
        // IN – LƯU HÓA ĐƠN
        //=========================================================
        private async void btnPrint_Click(object sender, EventArgs e)
        {
            if (cart.Rows.Count == 0)
            {
                MessageBox.Show("Giỏ hàng trống!", "Chú ý", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            if (cboCustomerID.SelectedIndex < 0 || cboEmployeeID.SelectedIndex < 0)
            {
                MessageBox.Show("Vui lòng chọn khách hàng và nhân viên!", "Thiếu dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int insertedId = 0;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    using (SqlTransaction tran = conn.BeginTransaction())
                    {
                        try
                        {
                            using (SqlCommand cmd = new SqlCommand(
                                "INSERT INTO Invoice (CustomerID, EmployeeID, CreatedDate) VALUES (@c,@e,@d); SELECT CAST(SCOPE_IDENTITY() AS int);",
                                conn, tran))
                            {
                                cmd.Parameters.AddWithValue("@c", cboCustomerID.SelectedValue);
                                cmd.Parameters.AddWithValue("@e", cboEmployeeID.SelectedValue);
                                cmd.Parameters.AddWithValue("@d", dtpSaleDate.Value);

                                insertedId = Convert.ToInt32(cmd.ExecuteScalar());
                            }

                            foreach (DataRow r in cart.Rows)
                            {
                                using (SqlCommand cmd2 = new SqlCommand(
                                    "INSERT INTO InvoiceDetail (InvoiceID, ProductID, Quantity) VALUES (@id,@p,@q)",
                                    conn, tran))
                                {
                                    cmd2.Parameters.AddWithValue("@id", insertedId);
                                    cmd2.Parameters.AddWithValue("@p", r["ProductID"]);
                                    cmd2.Parameters.AddWithValue("@q", r["Quantity"]);
                                    cmd2.ExecuteNonQuery();
                                }
                            }

                            tran.Commit();
                            MessageBox.Show($"Lưu hóa đơn thành công! Mã HD: {insertedId}", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                            // reload danh sách invoice (nếu cần)
                            await LoadInvoiceListAsync();

                            // in hóa đơn
                            PrintBill(insertedId);

                            // reset form
                            ResetForm();
                        }
                        catch (Exception ex)
                        {
                            try { tran.Rollback(); } catch { }
                            MessageBox.Show("Lỗi khi lưu hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối CSDL: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        //=========================================================
        // IN HÓA ĐƠN (HIỂN THỊ)
        //=========================================================
        private void PrintBill(int id)
        {
            decimal total = 0;
            foreach (DataRow r in cart.Rows)
                total += (decimal)r["IntoMoney"];

            string bill = "════════════════════════════════\n";
            bill += "         HÓA ĐƠN BÁN HÀNG\n";
            bill += "════════════════════════════════\n";
            bill += $"Mã HD: {id}\n";
            bill += $"Ngày: {dtpSaleDate.Value:dd/MM/yyyy}\n";
            bill += $"NV: {txtEmployeeName.Text}\n";
            bill += $"KH: {txtCustomerName.Text} - {txtPhone.Text}\n";
            bill += $"ĐC: {txtAddress.Text}\n\n";

            foreach (DataRow r in cart.Rows)
            {
                bill += $"{r["ProductName"],-25} {r["Quantity"],3} x {((decimal)r["UnitPrice"]):N0} = {((decimal)r["IntoMoney"]):N0}\n";
            }

            bill += "────────────────────────────────\n";
            bill += $"Tổng tiền: {total:N0} VND\n";
            bill += "CẢM ƠN QUÝ KHÁCH!\n";

            MessageBox.Show(bill, "HÓA ĐƠN", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        //=========================================================
        // RESET FORM
        //=========================================================
        private void ResetForm()
        {
            cart.Clear();

            txtInvoiceID.Text = "";
            txtCustomerName.Text = "";
            txtEmployeeName.Text = "";
            txtAddress.Text = "";
            txtPhone.Text = "";
            txtProductName.Text = "";
            txtUnitPrice.Text = "";
            txtQuantity.Text = "";
            txtIntoMoney.Text = "0";

            cboCustomerID.SelectedIndex = (cboCustomerID.Items.Count > 0) ? 0 : -1;
            cboEmployeeID.SelectedIndex = (cboEmployeeID.Items.Count > 0) ? 0 : -1;
            cboProductID.SelectedIndex = (cboProductID.Items.Count > 0) ? 0 : -1;

            dgvCart.DataSource = cart;
            FormatGrid();
        }

        //=========================================================
        // TÌM HÓA ĐƠN
        //=========================================================
        private void cboSearchInvoice_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoading || cboSearchInvoice.SelectedIndex < 0) return;

            if (int.TryParse(cboSearchInvoice.SelectedValue?.ToString(), out int id))
            {
                LoadInvoice(id);
            }
        }

        private void LoadInvoice(int id)
        {
            isLoading = true;

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    using (SqlCommand cmd = new SqlCommand(@"
                        SELECT i.InvoiceID, i.CreatedDate,
                               c.CustomerID, c.FullName AS CusName, c.Address, c.Phone,
                               e.EmployeeID, e.FullName AS EmpName
                        FROM Invoice i
                        JOIN Customer c ON c.CustomerID = i.CustomerID
                        JOIN Employee e ON e.EmployeeID = i.EmployeeID
                        WHERE i.InvoiceID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        using (SqlDataReader rd = cmd.ExecuteReader())
                        {
                            if (rd.Read())
                            {
                                txtInvoiceID.Text = rd["InvoiceID"]?.ToString() ?? "";
                                dtpSaleDate.Value = Convert.ToDateTime(rd["CreatedDate"]);

                                // set selected values (sẽ trigger events nhưng isLoading=true chặn)
                                object cus = rd["CustomerID"];
                                object emp = rd["EmployeeID"];
                                if (cus != null) cboCustomerID.SelectedValue = cus;
                                if (emp != null) cboEmployeeID.SelectedValue = emp;

                                txtCustomerName.Text = rd["CusName"]?.ToString() ?? "";
                                txtAddress.Text = rd["Address"]?.ToString() ?? "";
                                txtPhone.Text = rd["Phone"]?.ToString() ?? "";
                                txtEmployeeName.Text = rd["EmpName"]?.ToString() ?? "";
                            }
                        }
                    }

                    using (SqlDataAdapter da = new SqlDataAdapter(@"
                        SELECT d.ProductID, p.ProductName, p.UnitPrice, d.Quantity,
                               (p.UnitPrice * d.Quantity) AS IntoMoney
                        FROM InvoiceDetail d
                        JOIN Product p ON p.ProductID = d.ProductID
                        WHERE d.InvoiceID = @id", conn))
                    {
                        da.SelectCommand.Parameters.AddWithValue("@id", id);
                        cart.Clear();
                        da.Fill(cart);
                        dgvCart.DataSource = cart;
                        FormatGrid();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tìm hóa đơn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            isLoading = false;
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnSreach_Click(object sender, EventArgs e)
        {
            frmSearch frm = new frmSearch();
            this.Hide();
            frm.ShowDialog();
        }

        private void frmProduct_Load_1(object sender, EventArgs e)
        {
            Program.ApplySettingsToForm(this); // Áp dụng cả Theme + Font đúng cài đặt
        }
    }
}
