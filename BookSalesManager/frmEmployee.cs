using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text.RegularExpressions;
using System.Windows.Forms;

namespace BookSalesManager
{
    public partial class frmEmployee : Form
    {
        private readonly string connectionString =
            "Data Source=QUYTRAN\\MATERMOS;Initial Catalog=BooksManage;Integrated Security=True";

        public frmEmployee()
        {
            InitializeComponent();
        }

        private void frmEmployee_Load(object sender, EventArgs e)
        {
            LoadData();
            dgvView.CellClick += dgvView_CellClick;
            dgvView.DataBindingComplete += dgvView_DataBindingComplete;
            btnChooseImage.Click += btnChooseImage_Click;
            Program.ApplySettingsToForm(this); // Áp dụng cả Theme + Font đúng cài đặt
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT EmployeeID, FirstName, LastName, Gender,
                                    BirthDate, Address, Phone, Photo FROM Employee";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvView.DataSource = dt;

                    // English column headers
                    dgvView.Columns["EmployeeID"].HeaderText = "ID";
                    dgvView.Columns["FirstName"].HeaderText = "First Name";
                    dgvView.Columns["LastName"].HeaderText = "Last Name";
                    dgvView.Columns["BirthDate"].HeaderText = "Birth Date";
                    dgvView.Columns["Address"].HeaderText = "Address";
                    dgvView.Columns["Phone"].HeaderText = "Phone";

                    // Hide original Gender column and add new "Gender" text column
                    dgvView.Columns["Gender"].Visible = false;

                    if (dgvView.Columns["GenderDisplay"] == null)
                    {
                        DataGridViewTextBoxColumn col = new DataGridViewTextBoxColumn
                        {
                            Name = "GenderDisplay",
                            HeaderText = "Gender",
                            ReadOnly = true
                        };
                        dgvView.Columns.Insert(3, col); // Insert after Last Name
                    }

                    foreach (DataGridViewRow row in dgvView.Rows)
                    {
                        if (!row.IsNewRow)
                        {
                            var val = row.Cells["Gender"].Value;
                            if (val != null && val != DBNull.Value)
                            {
                                row.Cells["GenderDisplay"].Value = Convert.ToBoolean(val) ? "Male" : "Female";
                            }
                            else
                            {
                                row.Cells["GenderDisplay"].Value = "Female";
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                ofd.Title = "Select Employee Photo";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picEmployee.Image = Image.FromFile(ofd.FileName);
                    picEmployee.Tag = ofd.FileName;
                }
            }
        }

        private byte[] GetImageBytes()
        {
            if (picEmployee.Image == null || picEmployee.Tag == null) return null;
            string path = picEmployee.Tag.ToString();
            if (!File.Exists(path)) return null;
            return File.ReadAllBytes(path);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text) ||
                string.IsNullOrWhiteSpace(txtFirstName.Text) ||
                string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("Please fill in ID, First Name and Last Name!", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!rbMale.Checked && !rbFemale.Checked)
            {
                MessageBox.Show("Please select gender!", "Missing Information",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!string.IsNullOrWhiteSpace(txtPhone.Text) &&
                !Regex.IsMatch(txtPhone.Text.Trim(), @"^\d{9,11}$"))
            {
                MessageBox.Show("Phone number must be 9-11 digits!", "Invalid Format",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (picEmployee.Image == null)
            {
                MessageBox.Show("Please select a photo!", "Missing Photo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            byte[] photo = GetImageBytes();
            if (photo == null)
            {
                MessageBox.Show("Cannot read image file!", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Check duplicate ID
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Employee WHERE EmployeeID = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtID.Text.Trim());
                        if ((int)cmd.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Employee ID already exists!", "Duplicate ID",
                                MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string sql = @"INSERT INTO Employee (EmployeeID, FirstName, LastName, Gender, BirthDate, Address, Phone, Photo)
                                   VALUES (@id, @fn, @ln, @gender, @birth, @addr, @phone, @photo)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtID.Text.Trim());
                        cmd.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@ln", txtLastName.Text.Trim());
                        cmd.Parameters.AddWithValue("@gender", rbMale.Checked);
                        cmd.Parameters.AddWithValue("@birth", dtpNgaySinh.Value.Date);
                        cmd.Parameters.AddWithValue("@addr", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@photo", photo);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Employee added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text))
            {
                MessageBox.Show("Please select an employee to edit!", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    byte[] photo = null;
                    if (picEmployee.Tag != null && picEmployee.Tag.ToString() != "fromDB")
                    {
                        string path = picEmployee.Tag.ToString();
                        if (File.Exists(path))
                            photo = File.ReadAllBytes(path);
                    }

                    string sql = @"UPDATE Employee SET FirstName=@fn, LastName=@ln, Gender=@gender,
                                  BirthDate=@birth, Address=@addr, Phone=@phone, Photo=@photo 
                                  WHERE EmployeeID=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", txtID.Text.Trim());
                        cmd.Parameters.AddWithValue("@fn", txtFirstName.Text.Trim());
                        cmd.Parameters.AddWithValue("@ln", txtLastName.Text.Trim());
                        cmd.Parameters.AddWithValue("@gender", rbMale.Checked);
                        cmd.Parameters.AddWithValue("@birth", dtpNgaySinh.Value.Date);
                        cmd.Parameters.AddWithValue("@addr", string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim());
                        cmd.Parameters.AddWithValue("@phone", string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim());
                        cmd.Parameters.AddWithValue("@photo", photo ?? (object)DBNull.Value);
                        cmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Employee updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Edit error: " + ex.Message, "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtID.Text)) return;

            if (MessageBox.Show("Delete this employee?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection conn = new SqlConnection(connectionString))
                    {
                        conn.Open();
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Employee WHERE EmployeeID=@id", conn))
                        {
                            cmd.Parameters.AddWithValue("@id", txtID.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }
                    }
                    MessageBox.Show("Employee deleted successfully!", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Delete error: " + ex.Message, "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvView.Rows.Count - 1) return;
            if (e.ColumnIndex >= 0 && dgvView.Columns[e.ColumnIndex].Name == "PhotoColumn") return;

            DataGridViewRow row = dgvView.Rows[e.RowIndex];

            txtID.Text = row.Cells["EmployeeID"].Value?.ToString() ?? "";
            txtFirstName.Text = row.Cells["FirstName"].Value?.ToString() ?? "";
            txtLastName.Text = row.Cells["LastName"].Value?.ToString() ?? "";
            txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
            txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";

            // Gender
            if (row.Cells["Gender"].Value != null && row.Cells["Gender"].Value != DBNull.Value)
            {
                bool isMale = Convert.ToBoolean(row.Cells["Gender"].Value);
                rbMale.Checked = isMale;
                rbFemale.Checked = !isMale;
            }
            else
            {
                rbMale.Checked = true;
                rbFemale.Checked = false;
            }

            if (row.Cells["BirthDate"].Value != null && row.Cells["BirthDate"].Value != DBNull.Value)
                dtpNgaySinh.Value = Convert.ToDateTime(row.Cells["BirthDate"].Value);

            // Photo
            object photoValue = row.Cells["Photo"].Value;
            if (photoValue != null && photoValue != DBNull.Value)
            {
                try
                {
                    if (photoValue is byte[] bytes)
                    {
                        using (MemoryStream ms = new MemoryStream(bytes))
                        {
                            picEmployee.Image = Image.FromStream(ms);
                            picEmployee.Tag = "fromDB";
                        }
                    }
                    else if (photoValue is string path && File.Exists(path))
                    {
                        picEmployee.Image = Image.FromFile(path);
                        picEmployee.Tag = path;
                    }
                }
                catch
                {
                    picEmployee.Image = null;
                    picEmployee.Tag = null;
                }
            }
            else
            {
                picEmployee.Image = null;
                picEmployee.Tag = null;
            }
        }

        private void dgvView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvView.Columns["Photo"] != null)
                dgvView.Columns["Photo"].Visible = false;

            if (dgvView.Columns["PhotoColumn"] == null)
            {
                var imgCol = new DataGridViewImageColumn
                {
                    Name = "PhotoColumn",
                    HeaderText = "Photo",
                    ImageLayout = DataGridViewImageCellLayout.Zoom
                };
                dgvView.Columns.Insert(7, imgCol);
            }

            foreach (DataGridViewRow row in dgvView.Rows)
            {
                object val = row.Cells["Photo"].Value;
                if (val != null && val != DBNull.Value)
                {
                    try
                    {
                        if (val is byte[] bytes)
                        {
                            using (MemoryStream ms = new MemoryStream(bytes))
                                row.Cells["PhotoColumn"].Value = Image.FromStream(ms);
                        }
                        else if (val is string path && File.Exists(path))
                        {
                            row.Cells["PhotoColumn"].Value = Image.FromFile(path);
                        }
                        else
                        {
                            row.Cells["PhotoColumn"].Value = SystemIcons.Shield.ToBitmap();
                        }
                    }
                    catch
                    {
                        row.Cells["PhotoColumn"].Value = SystemIcons.Shield.ToBitmap();
                    }
                }
                else
                {
                    row.Cells["PhotoColumn"].Value = SystemIcons.Shield.ToBitmap();
                }
            }
        }

       

        private void ClearInputs()
        {
            txtID.Clear();
            txtFirstName.Clear();
            txtLastName.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            rbMale.Checked = true;
            rbFemale.Checked = false;
            dtpNgaySinh.Value = DateTime.Today;
            picEmployee.Image = null;
            picEmployee.Tag = null;
            txtID.Focus();
        }

        private void frmEmployee_FormClosed(object sender, FormClosedEventArgs e)
        {
            Application.Exit();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dgvView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

     
        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void btnSreach_Click(object sender, EventArgs e)
        {
            frmSearch frm = new frmSearch();
            this.Hide();
            frm.ShowDialog();
        }
    }
}