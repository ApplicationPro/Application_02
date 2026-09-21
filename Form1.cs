using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Text.RegularExpressions;
using System.Data.SqlClient;

namespace Application_02
{
    public partial class frmUserAccount : Form
    {
        private readonly string connectionString = @"Data Source=DESKTOPHP\SQLEXPRESS;Initial Catalog=UserAccount;Integrated Security=True";
        public frmUserAccount()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.MinimizeBox = true;
            this.Width = 800;
            this.Height = 900;
            // Title
            lblTitle.Text = "User Account";
            lblTitle.Font = new Font("Microsoft Sans Serif", 18, FontStyle.Bold);
            lblTitle.TextAlign = ContentAlignment.MiddleCenter;
            lblTitle.ForeColor = Color.DarkBlue;
            lblTitle.BackColor = Color.White;
            lblTitle.BorderStyle = BorderStyle.FixedSingle;
            lblTitle.AutoSize = false;
            lblTitle.Size = new System.Drawing.Size(400, 40);
            // GroupBox User Account
            grpUserAccount.Text = "User Account";
            grpUserAccount.Font = new Font("Microsoft Sans Serif", 11);
            lblId.Text = "Id";
            lblUserName.Text = "User Name";
            lblTelephone.Text = "Telephone";
            lblEMail.Text = "E-Mail";
            txtId.Text = string.Empty;
            txtId.MaxLength = 10;
            txtId.TextAlign = (HorizontalAlignment)RightToLeft.Yes;
            txtId.Width = 200;
            txtId.Height = 30;
            txtId.ReadOnly = true;
            txtUserName.Text = string.Empty;
            txtUserName.MaxLength = 30;
            txtUserName.CharacterCasing = CharacterCasing.Normal;
            txtUserName.Width = 200;
            txtUserName.Height = 30;
            txtTelephone.Text = string.Empty;
            txtTelephone.MaxLength = 20;
            txtTelephone.Width = 200;
            txtTelephone.Height = 30;
            txtEMail.Text = string.Empty;
            txtEMail.MaxLength = 40;
            txtEMail.Width = 200;
            txtEMail.Height = 30;
            txtSearch.Text = string.Empty;
            txtSearch.MaxLength = 30;
            txtSearch.Width = 200;
            txtSearch.Height = 30;
            btnAdd.Text = "Add";
            btnAdd.Height = 30;
            btnAdd.Width = 120;
            btnModify.Text = "Modify";
            btnModify.Height = 30;
            btnModify.Width = 120;
            btnDelete.Text = "Delete";
            btnDelete.Height = 30;
            btnDelete.Width = 120;
            btnReset.Text = "Reset";
            btnReset.Height = 30;
            btnReset.Width = 120;
            btnSearch.Text = "Search";
            btnSearch.Height = 30;
            btnSearch.Width = 120;
            // DataGridView
            grvData.Font = new Font("Microsoft Sans Serif", 11);
            grvData.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            DisplayData();
            ResetData();
        }

        private void txtTelephone_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar))
            {
                MessageBox.Show("Please enter your Telephone  number", "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                e.Handled = true;
            }
        }


        private void grvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = this.grvData.Rows[e.RowIndex];
                txtId.Text = row.Cells["Id"].Value.ToString();
                txtUserName.Text = row.Cells["UserName"].Value.ToString();
                txtTelephone.Text = row.Cells["Telephone"].Value.ToString();
                txtEMail.Text = row.Cells["EMail"].Value.ToString();
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            string userName = txtUserName.Text.Trim();
            string telephone = txtTelephone.Text.Trim();
            string email = txtEMail.Text.Trim();

            if (string.IsNullOrWhiteSpace(userName) ||
                string.IsNullOrWhiteSpace(telephone) ||
                string.IsNullOrWhiteSpace(email))
            {
                MessageBox.Show("Please enter your User Account", "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection MyConnection = new SqlConnection(connectionString))
            {
                try
                {
                    MyConnection.Open();
                    string query = "INSERT INTO tblUsers (UserName, Telephone, EMail) VALUES (@UserName, @Telephone, @EMail);" +
                                   "SELECT SCOPE_IDENTITY();";

                    using (SqlCommand cmd = new SqlCommand(query, MyConnection))
                    {
                        cmd.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = userName;
                        cmd.Parameters.Add("@Telephone", SqlDbType.NVarChar).Value = telephone;
                        cmd.Parameters.Add("@EMail", SqlDbType.NVarChar).Value = email;

                        int newId = Convert.ToInt32(cmd.ExecuteScalar());
                        txtId.Text = newId.ToString();

                        MessageBox.Show("User added successfully ID: " + newId, "User Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ResetData();
                    }
                    MyConnection.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error: " + ex.Message, "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An unexpected error occurred : " + ex.Message, "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            DisplayData();
        }

        public void DisplayData()
        {
            using (SqlConnection MyConnection = new SqlConnection(connectionString))
            {
                try
                {
                    MyConnection.Open();
                    string query = "SELECT * FROM tblUsers";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, MyConnection))
                    {
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        grvData.DataSource = dt;
                    }
                    MyConnection.Close();
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message, "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An unexpected error occurred: " + ex.Message, "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }
        public void ResetData()
        {
            DisplayData();
            txtId.Text = string.Empty;
            txtUserName.Text = string.Empty;
            txtTelephone.Text = string.Empty;
            txtEMail.Text = string.Empty;
            txtSearch.Text = string.Empty;
            txtUserName.Focus();
            // DataGridView
            grvData.Columns["Id"].Width = 70;
            grvData.Columns["UserName"].Width = 180;
            grvData.Columns["Telephone"].Width = 180;
            grvData.Columns["EMail"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        }



        private void btnModify_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Please select a User to modify", "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            string userId = txtId.Text.Trim();
            string newUserName = txtUserName.Text.Trim();
            string newTelephone = txtTelephone.Text.Trim();
            string newEmail = txtEMail.Text.Trim();

            if (string.IsNullOrWhiteSpace(newUserName) ||
                string.IsNullOrWhiteSpace(newTelephone) ||
                string.IsNullOrWhiteSpace(newEmail))
            {
                MessageBox.Show("Please enter your User Account to modify", "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            using (SqlConnection MyConnection = new SqlConnection(connectionString))
            {
                try
                {
                    MyConnection.Open();
                    string query = "UPDATE tblUsers SET UserName = @UserName, Telephone = @Telephone, EMail = @EMail WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, MyConnection))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = Convert.ToInt32(userId);
                        cmd.Parameters.Add("@UserName", SqlDbType.NVarChar).Value = newUserName;
                        cmd.Parameters.Add("@Telephone", SqlDbType.NVarChar).Value = newTelephone;
                        cmd.Parameters.Add("@EMail", SqlDbType.NVarChar).Value = newEmail;

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("User updated successfully", "User Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ResetData();
                        }
                        else
                        {
                            MessageBox.Show("No User was updated. Check the ID.", "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error during modification : " + ex.Message, "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An unexpected error occurred : " + ex.Message, "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            DisplayData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtId.Text))
            {
                MessageBox.Show("Please select a User to delete", "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult confirmResult = MessageBox.Show(
                "Deletion Confirmation",
                "User Account",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmResult == DialogResult.No)
            {
                return;
            }
            string userId = txtId.Text.Trim();

            using (SqlConnection MyConnection = new SqlConnection(connectionString))
            {
                try
                {
                    MyConnection.Open();
                    string query = "DELETE FROM tblUsers WHERE Id = @Id";

                    using (SqlCommand cmd = new SqlCommand(query, MyConnection))
                    {
                        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = Convert.ToInt32(userId);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("User deleted successfully", "User Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            ResetData();
                        }
                        else
                        {
                            MessageBox.Show("No contact was deleted. Check the ID", "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error during deletion : " + ex.Message, "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An unexpected error occurred : " + ex.Message, "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            DisplayData();
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetData();
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchUser = txtSearch.Text.Trim();

            if (string.IsNullOrWhiteSpace(searchUser))
            {
                MessageBox.Show("Please enter a User Name to search", "User Account", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ResetData();
                DisplayData();
                return;
            }

            using (SqlConnection MyConnection = new SqlConnection(connectionString))
            {
                try
                {
                    MyConnection.Open();
                    string query = "SELECT * FROM tblUsers WHERE UserName LIKE @searchUser";

                    using (SqlCommand cmd = new SqlCommand(query, MyConnection))
                    {
                        cmd.Parameters.Add("@searchUser", SqlDbType.NVarChar).Value = "%" + searchUser + "%";

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            DataTable dt = new DataTable();
                            da.Fill(dt);

                            grvData.DataSource = dt;

                            if (dt.Rows.Count > 0)
                            {
                                DataRow row = dt.Rows[0];
                                txtId.Text = row["Id"].ToString();
                                txtUserName.Text = row["UserName"].ToString();
                                txtTelephone.Text = row["Telephone"].ToString();
                                txtEMail.Text = row["EMail"].ToString();

                                MessageBox.Show(
                                    $"{dt.Rows.Count} Users found",
                                    "User Account",
                                    MessageBoxButtons.OK,
                                    MessageBoxIcon.Information
                                );
                            }
                            else
                            {
                                MessageBox.Show("No Users found", "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                                ResetData();
                            }
                        }
                    }
                }
                catch (SqlException ex)
                {
                    MessageBox.Show("Database error during search : " + ex.Message, "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An unexpected error occurred : " + ex.Message, "User Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void txtEMail_Leave(object sender, EventArgs e)
        {
            if (!IsValidEmail(txtEMail.Text))
            {
                MessageBox.Show("Please enter a correct E-Mail", "Application", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtEMail.Focus();
            }
        }
        private bool IsValidEmail(string email)
        {
            string pattern = @"^[^@\s]+@[^@\s]+\.[^@\s]+$";
            return Regex.IsMatch(email, pattern);
        }
    }
}

