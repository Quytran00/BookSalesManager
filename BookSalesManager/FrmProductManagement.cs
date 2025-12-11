using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BookSalesManager
{
    public partial class FrmProductManagement : Form
    {
        private readonly string connectionString =
            "Data Source=QUYTRAN\\MATERMOS;Initial Catalog=BooksManage;Integrated Security=True";
        private string photoPath = "";

        public FrmProductManagement()
        {
            InitializeComponent();
        }

        private void FrmProductManagement_Load(object sender, EventArgs e)
        {
            LoadDataToGrid();
            dgvProduct.CellClick += dgvProduct_CellClick;
            Program.ApplySettingsToForm(this); // Áp dụng cả Theme + Font đúng cài đặt
        }

        private void LoadDataToGrid(string searchText = "")
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"
                        SELECT ProductID, ProductName, MaterialCode, Quantity,
                               ImportPrice, UnitPrice, Note, PhotoPath
                        FROM dbo.Product";
                    if (!string.IsNullOrWhiteSpace(searchText))
                        query += " WHERE ProductID LIKE @search OR ProductName LIKE @search";
                    query += " ORDER BY ProductID";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(searchText))
                            cmd.Parameters.AddWithValue("@search", "%" + searchText.Trim() + "%");

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);
                            dgvProduct.DataSource = dt;

                            // Đổi tên cột hiển thị
                            if (dgvProduct.Columns["ProductID"] != null)
                                dgvProduct.Columns["ProductID"].HeaderText = "ID";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dữ liệu: " + ex.Message);
            }
        }

        // CHỌN DÒNG → HIỆN THÔNG TIN
        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.RowIndex < dgvProduct.Rows.Count)
            {
                DataGridViewRow row = dgvProduct.Rows[e.RowIndex];

                txtProductCode.Text = row.Cells["ProductID"].Value?.ToString() ?? "";
                txtProductName.Text = row.Cells["ProductName"].Value?.ToString() ?? "";
                txtMaterialCode.Text = row.Cells["MaterialCode"].Value?.ToString() ?? "";
                txtQuantity.Text = row.Cells["Quantity"].Value?.ToString() ?? "";
                txtImportPrice.Text = row.Cells["ImportPrice"].Value?.ToString() ?? "";
                txtUnitPrice.Text = row.Cells["UnitPrice"].Value?.ToString() ?? "";
                txtNote.Text = row.Cells["Note"].Value?.ToString() ?? "";

                photoPath = row.Cells["PhotoPath"].Value?.ToString() ?? "";
                if (!string.IsNullOrEmpty(photoPath) && File.Exists(photoPath))
                {
                    picPhoto.Image = Image.FromFile(photoPath);
                    picPhoto.SizeMode = PictureBoxSizeMode.Zoom;
                }
                else
                {
                    picPhoto.Image = null;
                }
            }
        }

        private void btnSelectPhoto_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Title = "Chọn ảnh sản phẩm";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    photoPath = ofd.FileName;
                    picPhoto.Image = Image.FromFile(photoPath);
                    picPhoto.SizeMode = PictureBoxSizeMode.Zoom;
                }
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductCode.Text))
            {
                MessageBox.Show("Vui lòng nhập Mã sản phẩm!", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtProductCode.Focus(); return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"INSERT INTO dbo.Product 
                        (ProductID, ProductName, MaterialCode, Quantity, ImportPrice, UnitPrice, Note, PhotoPath)
                        VALUES (@id, @name, @mat, @qty, @import, @unit, @note, @photo)";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtProductCode.Text.Trim());
                        cmd.Parameters.AddWithValue("@name", txtProductName.Text.Trim());
                        cmd.Parameters.AddWithValue("@mat", string.IsNullOrEmpty(txtMaterialCode.Text) ? (object)DBNull.Value : txtMaterialCode.Text.Trim());
                        cmd.Parameters.AddWithValue("@qty", string.IsNullOrEmpty(txtQuantity.Text) ? 0 : int.Parse(txtQuantity.Text));
                        cmd.Parameters.AddWithValue("@import", string.IsNullOrEmpty(txtImportPrice.Text) ? 0m : decimal.Parse(txtImportPrice.Text));
                        cmd.Parameters.AddWithValue("@unit", string.IsNullOrEmpty(txtUnitPrice.Text) ? 0m : decimal.Parse(txtUnitPrice.Text));
                        cmd.Parameters.AddWithValue("@note", string.IsNullOrEmpty(txtNote.Text) ? (object)DBNull.Value : txtNote.Text.Trim());
                        cmd.Parameters.AddWithValue("@photo", string.IsNullOrEmpty(photoPath) ? (object)DBNull.Value : photoPath);
                        cmd.ExecuteNonQuery();
                    }
                }
                MessageBox.Show("Thêm sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadDataToGrid();
                ClearFields();
            }
            catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
            {
                MessageBox.Show("Mã sản phẩm đã tồn tại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi thêm: " + ex.Message);
            }
        }

        // NÚT SỬA – ĐÃ HOÀN CHỈNH
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductCode.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!", "Chưa chọn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"UPDATE dbo.Product SET 
                        ProductName=@name, MaterialCode=@mat, Quantity=@qty,
                        ImportPrice=@import, UnitPrice=@unit, Note=@note, PhotoPath=@photo
                        WHERE ProductID=@id";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtProductCode.Text.Trim());
                        cmd.Parameters.AddWithValue("@name", txtProductName.Text.Trim());
                        cmd.Parameters.AddWithValue("@mat", string.IsNullOrEmpty(txtMaterialCode.Text) ? (object)DBNull.Value : txtMaterialCode.Text.Trim());
                        cmd.Parameters.AddWithValue("@qty", string.IsNullOrEmpty(txtQuantity.Text) ? 0 : int.Parse(txtQuantity.Text));
                        cmd.Parameters.AddWithValue("@import", string.IsNullOrEmpty(txtImportPrice.Text) ? 0m : decimal.Parse(txtImportPrice.Text));
                        cmd.Parameters.AddWithValue("@unit", string.IsNullOrEmpty(txtUnitPrice.Text) ? 0m : decimal.Parse(txtUnitPrice.Text));
                        cmd.Parameters.AddWithValue("@note", string.IsNullOrEmpty(txtNote.Text) ? (object)DBNull.Value : txtNote.Text.Trim());
                        cmd.Parameters.AddWithValue("@photo", string.IsNullOrEmpty(photoPath) ? (object)DBNull.Value : photoPath);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            MessageBox.Show("Cập nhật thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            LoadDataToGrid();
                            ClearFields();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi sửa: " + ex.Message);
            }
        }

        // NÚT XÓA – ĐÃ HOÀN CHỈNH, CHẠY NGON 100%
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtProductCode.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Chưa chọn", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn xóa sản phẩm này?", "Xác nhận xóa",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Product WHERE ProductID = @id", conn))
                        {
                            cmd.Parameters.AddWithValue("@id", txtProductCode.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Xóa sản phẩm thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDataToGrid();
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi xóa: " + ex.Message);
                }
            }
        }
        private void btnShowList_Click(object sender, EventArgs e)
        {
           
            LoadDataToGrid();
            ClearFields();
        }

        private void btnExit_Click(object sender, EventArgs e) => this.Close();

        private void ClearFields()
        {
            txtProductCode.Clear();
            txtProductName.Clear();
            txtMaterialCode.Clear();
            txtQuantity.Clear();
            txtImportPrice.Clear();
            txtUnitPrice.Clear();
            txtNote.Clear();
            picPhoto.Image = null;
            photoPath = "";
            txtProductCode.Focus();
        }

        private void btnSreach_Click(object sender, EventArgs e)
        {
            frmSearch frm = new frmSearch();
            this.Hide();
            frm.ShowDialog();
        }
    }
}