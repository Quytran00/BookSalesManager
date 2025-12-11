using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace BookSalesManager
{
    public partial class frmCustomer : Form
    {
        private readonly string connectionString =
            "Data Source=QUYTRAN\\MATERMOS;Initial Catalog=BooksManage;Integrated Security=True";
        private readonly string photoFolder = Path.Combine(Application.StartupPath, "CustomerPhotos");

        public frmCustomer()
        {
            InitializeComponent();
            if (!Directory.Exists(photoFolder)) Directory.CreateDirectory(photoFolder);
        }

        private void frmCustomer_Load(object sender, EventArgs e)
        {
            LoadData();
            Program.ApplySettingsToForm(this); // Áp dụng cả Theme + Font đúng cài đặt

            dgvView.CellClick += dgvView_CellClick;
            dgvView.DataBindingComplete += dgvView_DataBindingComplete;
            btnChooseImage.Click += btnChooseImage_Click;
            btnAdd.Click += btnAdd_Click;
            btnEdit.Click += btnEdit_Click;
            btnDelete.Click += btnDelete_Click;
            btnExit.Click += btnExit_Click;
          
        }

        private void LoadData()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT CustomerID, FullName, Address, Phone, Gender, BirthDate FROM Customer";
                    SqlDataAdapter da = new SqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dt.Columns.Add("Age", typeof(int));
                    dt.Columns.Add("GenderText", typeof(string));
                    dt.Columns.Add("PhotoPath", typeof(string));

                    foreach (DataRow row in dt.Rows)
                    {
                        // Tính tuổi
                        if (row["BirthDate"] != DBNull.Value)
                        {
                            DateTime birth = (DateTime)row["BirthDate"];
                            int age = DateTime.Now.Year - birth.Year;
                            if (DateTime.Now < birth.AddYears(age)) age--;
                            row["Age"] = age;
                        }

                        // Giới tính
                        row["GenderText"] = row["Gender"] == DBNull.Value ? "Unknown" :
                                           (bool)row["Gender"] ? "Male" : "Female";

                        // Ảnh
                        string id = row["CustomerID"].ToString();
                        string[] files = Directory.GetFiles(photoFolder, id + ".*");
                        row["PhotoPath"] = files.Length > 0 ? files[0] : null;
                    }

                    dgvView.DataSource = dt;

                    dgvView.Columns["CustomerID"].HeaderText = "ID";
                    dgvView.Columns["FullName"].HeaderText = "Full Name";
                    dgvView.Columns["Address"].HeaderText = "Address";
                    dgvView.Columns["Phone"].HeaderText = "Phone";
                    dgvView.Columns["GenderText"].HeaderText = "Gender";
                    dgvView.Columns["Age"].HeaderText = "Age";
                    dgvView.Columns["BirthDate"].HeaderText = "Birth Date";
                    dgvView.Columns["BirthDate"].DefaultCellStyle.Format = "dd/MM/yyyy";

                    dgvView.Columns["Gender"].Visible = false;
                    dgvView.Columns["PhotoPath"].Visible = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picEmployee.Image = Image.FromFile(ofd.FileName);
                    picEmployee.Tag = ofd.FileName;
                }
            }
        }

        private void SavePhoto(string customerId)
        {
            if (picEmployee.Image == null || picEmployee.Tag == null) return;
            string source = picEmployee.Tag.ToString();
            if (!File.Exists(source)) return;
            string ext = Path.GetExtension(source);
            string target = Path.Combine(photoFolder, customerId + ext);
            try
            {
                if (File.Exists(target)) File.Delete(target);
                File.Copy(source, target);
            }
            catch { }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text) || string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Please enter Customer ID and Full Name!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // Kiểm tra trùng ID
                    using (SqlCommand check = new SqlCommand("SELECT COUNT(*) FROM Customer WHERE CustomerID = @id", conn))
                    {
                        check.Parameters.AddWithValue("@id", txtCustomerID.Text.Trim());
                        if ((int)check.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("Customer ID already exists!", "Duplicate", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }
                    }

                    string sql = @"INSERT INTO Customer (CustomerID, FullName, Address, Phone, Gender, BirthDate)
                                   VALUES (@id, @name, @addr, @phone, @gender, @birth)";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.NVarChar).Value = txtCustomerID.Text.Trim();
                        cmd.Parameters.Add("@name", SqlDbType.NVarChar).Value = txtFullName.Text.Trim();
                        cmd.Parameters.Add("@addr", SqlDbType.NVarChar).Value =
                            string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim();
                        cmd.Parameters.Add("@phone", SqlDbType.NVarChar).Value =
                            string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim();

                        // Gender: BIT
                        cmd.Parameters.Add("@gender", SqlDbType.Bit).Value =
                            rbMale.Checked ? true : (rbFemale.Checked ? false : (object)DBNull.Value);

                        // BirthDate: DATE
                        cmd.Parameters.Add("@birth", SqlDbType.Date).Value =
                            dtpBirthDate.Value.Date == DateTime.Today ? (object)DBNull.Value : dtpBirthDate.Value.Date;

                        cmd.ExecuteNonQuery();
                    }

                    SavePhoto(txtCustomerID.Text.Trim());
                }

                MessageBox.Show("Customer added successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text))
            {
                MessageBox.Show("Please select a customer to edit!", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    string sql = @"UPDATE Customer SET FullName=@name, Address=@addr, Phone=@phone,
                                   Gender=@gender, BirthDate=@birth WHERE CustomerID=@id";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.NVarChar).Value = txtCustomerID.Text.Trim();
                        cmd.Parameters.Add("@name", SqlDbType.NVarChar).Value = txtFullName.Text.Trim();
                        cmd.Parameters.Add("@addr", SqlDbType.NVarChar).Value =
                            string.IsNullOrWhiteSpace(txtAddress.Text) ? (object)DBNull.Value : txtAddress.Text.Trim();
                        cmd.Parameters.Add("@phone", SqlDbType.NVarChar).Value =
                            string.IsNullOrWhiteSpace(txtPhone.Text) ? (object)DBNull.Value : txtPhone.Text.Trim();

                        cmd.Parameters.Add("@gender", SqlDbType.Bit).Value =
                            rbMale.Checked ? true : (rbFemale.Checked ? false : (object)DBNull.Value);

                        cmd.Parameters.Add("@birth", SqlDbType.Date).Value =
                            dtpBirthDate.Value.Date == DateTime.Today ? (object)DBNull.Value : dtpBirthDate.Value.Date;

                        cmd.ExecuteNonQuery();
                    }

                    SavePhoto(txtCustomerID.Text.Trim());
                }

                MessageBox.Show("Customer updated successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                ClearInputs();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Edit error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= dgvView.Rows.Count - 1) return;

            var row = dgvView.Rows[e.RowIndex];
            txtCustomerID.Text = row.Cells["CustomerID"].Value?.ToString() ?? "";
            txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
            txtAddress.Text = row.Cells["Address"].Value?.ToString() ?? "";
            txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";

            // Gender
            string gender = row.Cells["GenderText"].Value?.ToString();
            rbMale.Checked = gender == "Male";
            rbFemale.Checked = gender == "Female";

            // BirthDate
            if (row.Cells["BirthDate"].Value is DateTime birth)
                dtpBirthDate.Value = birth;

            // Photo
            string id = txtCustomerID.Text.Trim();
            string[] files = Directory.GetFiles(photoFolder, id + ".*");
            if (files.Length > 0)
            {
                picEmployee.Image = Image.FromFile(files[0]);
                picEmployee.Tag = files[0];
            }
            else
            {
                picEmployee.Image = null;
                picEmployee.Tag = null;
            }
        }

        private void dgvView_DataBindingComplete(object sender, DataGridViewBindingCompleteEventArgs e)
        {
            if (dgvView.Columns["PhotoCol"] != null) return;

            var col = new DataGridViewImageColumn
            {
                Name = "PhotoCol",
                HeaderText = "Photo",
                ImageLayout = DataGridViewImageCellLayout.Zoom,
                Width = 70
            };
            dgvView.Columns.Insert(0, col);

            foreach (DataGridViewRow r in dgvView.Rows)
            {
                if (r.IsNewRow) continue;
                string id = r.Cells["CustomerID"].Value?.ToString() ?? "";
                string[] files = Directory.GetFiles(photoFolder, id + ".*");
                r.Cells["PhotoCol"].Value = files.Length > 0
                    ? Image.FromFile(files[0])
                    : SystemIcons.Shield.ToBitmap();
                r.Height = 70;
            }
        }

        

        private void ClearInputs()
        {
            txtCustomerID.Clear();
            txtFullName.Clear();
            txtAddress.Clear();
            txtPhone.Clear();
            rbMale.Checked = true;
            dtpBirthDate.Value = DateTime.Today;
            picEmployee.Image = null;
            picEmployee.Tag = null;
            txtCustomerID.Focus();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerID.Text)) return;

            if (MessageBox.Show("Are you sure to delete this customer?", "Confirm Delete",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection c = new SqlConnection(connectionString))
                    {
                        c.Open();
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM Customer WHERE CustomerID = @id", c))
                        {
                            cmd.Parameters.AddWithValue("@id", txtCustomerID.Text.Trim());
                            cmd.ExecuteNonQuery();
                        }
                    }

                    string[] files = Directory.GetFiles(photoFolder, txtCustomerID.Text.Trim() + ".*");
                    foreach (string f in files) try { File.Delete(f); } catch { }

                    MessageBox.Show("Customer deleted successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Delete error: " + ex.Message);
                }
            }
        }

        private void btnExit_Click(object sender, EventArgs e) => this.Close();

        private void button1_Click(object sender, EventArgs e)
        {
            frmSearch frm = new frmSearch();
            this.Hide();
            frm.ShowDialog();
        }
    }
}