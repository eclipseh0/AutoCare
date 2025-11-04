using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using BCrypt.Net;

namespace PMSapp
{
    public partial class AuthForm : Form
    {
        private string connectionString = "server=localhost;database=pmsapp_db;uid=root;pwd=;";

        public AuthForm()
        {
            InitializeComponent();
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            string username = txtRegisterUsername.Text.Trim();
            string password = txtRegisterPassword.Text;
            string confirm = txtRegisterConfirm.Text;

            lblRegisterError.Text = "";
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblRegisterError.Text = "Username and password cannot be empty.";
                return;
            }

            if (password != confirm)
            {
                lblRegisterError.Text = "Passwords do not match.";
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@Username", username);
                        long count = (long)checkCmd.ExecuteScalar();
                        if (count > 0)
                        {
                            lblRegisterError.Text = "Username already exists.";
                            return;
                        }
                    }

                    string hashedPassword = BCrypt.Net.BCrypt.HashPassword(password);
                    string insertQuery = "INSERT INTO Users (Username, Password) VALUES (@Username, @Password)";
                    using (MySqlCommand insertCmd = new MySqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@Username", username);
                        insertCmd.Parameters.AddWithValue("@Password", hashedPassword);
                        insertCmd.ExecuteNonQuery();
                        MessageBox.Show($"Account registered for: {username}", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        panelRegister.Visible = false;
                        panelLogin.Visible = true;
                    }
                }
            }
            catch (MySqlException ex)
            {
                lblRegisterError.Text = $"Database error: {ex.Message}";
            }
            catch (Exception ex)
            {
                lblRegisterError.Text = $"Unexpected error: {ex.Message}";
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string username = txtLoginUsername.Text.Trim();
            string password = txtLoginPassword.Text;

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Username and password cannot be empty.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "SELECT Password FROM Users WHERE Username = @Username";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@Username", username);
                        object result = cmd.ExecuteScalar();
                        if (result == null)
                        {
                            MessageBox.Show("Invalid username.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        string storedHash = result.ToString();
                        if (BCrypt.Net.BCrypt.Verify(password, storedHash))
                        {
                            var carListForm = new UserCarListPanel(new DataBaseManager());
                            carListForm.SetWelcomeUsername(username);
                            carListForm.LoadCars();

                            carListForm.OnLogOutRequested += () =>
                            {
                                carListForm.Close();
                                this.Show();
                            };

                            carListForm.OnAddCarRequested += () =>
                            {
                                var addCarForm = new AddCarForm(username, new DataBaseManager());
                                addCarForm.FormClosed += (s, args) => carListForm.LoadCars();
                                addCarForm.ShowDialog();
                            };

                            this.Hide();
                            carListForm.Show();
                        }
                        else
                        {
                            MessageBox.Show("Invalid password.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Database error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unexpected error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void linkToRegister_Click(object sender, EventArgs e)
        {
            panelLogin.Visible = false;
            panelRegister.Visible = true;
        }

        private void linkToRegister_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            panelLogin.Visible = false;
            panelRegister.Visible = true;
        }

        private void linkToLogin_Click(object sender, EventArgs e)
        {
            panelRegister.Visible = false;
            panelLogin.Visible = true;
        }

        private void AuthForm_Load(object sender, EventArgs e)
        {
            panelLogin.Visible = true;
            panelRegister.Visible = false;
        }

        private void lblLoginTitle_Click(object sender, EventArgs e) { }

        private void label1_Click(object sender, EventArgs e) { }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            base.OnFormClosing(e);
            Environment.Exit(0);
        }
    }
}