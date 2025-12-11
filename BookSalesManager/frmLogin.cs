using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace BookSalesManager
{
    public partial class frmLogin : Form
    {
        private readonly string connectionString =
            "Data Source=QUYTRAN\\MATERMOS;Initial Catalog=BooksManage;Integrated Security=True";

        public frmLogin()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both Username and Password.",
                                "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    string checkUserQuery = "SELECT COUNT(*) FROM Account WHERE Username = @user";
                    using (SqlCommand checkCmd = new SqlCommand(checkUserQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@user", username);
                        if ((int)checkCmd.ExecuteScalar() == 0)
                        {
                            MessageBox.Show("Username not found!", "Login Failed",
                                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    string loginQuery = @"
                        SELECT a.Username, e.FirstName, e.LastName, a.RoleName
                        FROM Account a
                        JOIN Employee e ON a.EmployeeID = e.EmployeeID
                        WHERE a.Username = @user AND a.PasswordHash = @pass AND a.IsActive = 1";

                    using (SqlCommand cmd = new SqlCommand(loginQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        cmd.Parameters.AddWithValue("@pass", password);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string fullName = $"{reader["FirstName"]} {reader["LastName"]}".Trim();
                                string role = reader["RoleName"].ToString();

                                MessageBox.Show($"Welcome {fullName} ({role})!", "Login Successful",
                                                MessageBoxButtons.OK, MessageBoxIcon.Information);

                                MainForm main = new MainForm(role);
                                main.Show();
                                this.Hide();

                                Program.ApplySettings();
                            }
                            else
                            {
                                MessageBox.Show("Incorrect password!", "Login Failed",
                                                MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Database Error: {ex.Message}", "System Error",
                                MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            Program.ApplySettingsToForm(this); // Áp dụng cả Theme + Font đúng cài đặt
        }
    }
}