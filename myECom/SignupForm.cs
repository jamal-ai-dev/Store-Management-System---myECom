using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace myECom
{
    public partial class SignupForm : Form
    {
        private string connString = @"Data Source=JAMALNASIR\SQLEXPRESS01;Initial Catalog=myECom;Integrated Security=True";

        public SignupForm()
        {
            InitializeComponent();
        }






        private void SignupForm_Load(object sender, EventArgs e)
        {
            nametxt.Focus();
        }

        private void backbtn_Click(object sender, EventArgs e)
        {
            LoginForm login = new LoginForm();
            login.Show();
            this.Hide();
        }

        private void signupbtn_Click(object sender, EventArgs e)
        {
            ProcessSignup();
        }



        private void ProcessSignup()
        {
            string username = nametxt.Text.Trim();
            string email = emailtxt.Text.Trim();
            string password = passtxt.Text.Trim();
            string confirmPass = cpasstxt.Text.Trim();

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill out all required fields.", "Input Required", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string emailPattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.com$";
            if (!Regex.IsMatch(email, emailPattern, RegexOptions.IgnoreCase))
            {
                MessageBox.Show("Please enter a valid personal email address ending in '.com' (e.g., user@domain.com).", "Invalid Email", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                emailtxt.Focus();
                return;
            }

            if (password.Length < 8)
            {
                MessageBox.Show("Your password must be at least 8 characters long for security.", "Weak Password", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                passtxt.Focus();
                return;
            }

            if (password != confirmPass)
            {
                MessageBox.Show("Passwords do not match. Please try again.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cpasstxt.Clear();
                cpasstxt.Focus();
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connString))
                {
                    conn.Open();

                    string checkUserQuery = "SELECT COUNT(*) FROM USERS WHERE userName = @user";
                    using (SqlCommand checkCmd = new SqlCommand(checkUserQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@user", username);
                        if ((int)checkCmd.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("This username is already taken. Please choose another.", "Username Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            nametxt.Focus();
                            return;
                        }
                    }

                    string checkEmailQuery = "SELECT COUNT(*) FROM USERS WHERE userEmail = @email";
                    using (SqlCommand checkCmd = new SqlCommand(checkEmailQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@email", email);
                        if ((int)checkCmd.ExecuteScalar() > 0)
                        {
                            MessageBox.Show("An account with this email address already exists.", "Email Unavailable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            emailtxt.Focus();
                            return;
                        }
                    }

                    string insertQuery = "INSERT INTO USERS (userName, userEmail, userPass, userRole) VALUES (@user, @email, @pass, 'Customer')";
                    using (SqlCommand insertCmd = new SqlCommand(insertQuery, conn))
                    {
                        insertCmd.Parameters.AddWithValue("@user", username);
                        insertCmd.Parameters.AddWithValue("@email", email);
                        insertCmd.Parameters.AddWithValue("@pass", password);

                        insertCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Account created successfully! You can now log in.", "Welcome", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoginForm login = new LoginForm();
                login.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database connection error: " + ex.Message, "System Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void rightPanel_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}