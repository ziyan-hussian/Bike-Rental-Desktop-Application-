using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Common;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace WindowsFormsApp1
{
    public partial class register : Form
    {

        public register()
        {
            InitializeComponent();
            regbtn.Click += Regbtn_Click;
            clrbtn.Click += Clrbtn_Click;

        }

        private void Clrbtn_Click(object sender, EventArgs e)
        {
           
        }

        private void Regbtn_Click(object sender, EventArgs e)
        {
            string username = usernamebox.Text.Trim();
            string email = regemailbox.Text.Trim();
            string password = regpassbox.Text;

            // Validation: Check for empty fields
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("Please fill in all the fields.", "Missing Information", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validation: Username minimum 5 characters
            if (username.Length < 5)
            {
                MessageBox.Show("Username must be at least 5 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Validation: Password exactly 10 characters
            if (password.Length != 10)
            {
                MessageBox.Show("Password must be exactly 10 characters long.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (SqlConnection conn = dbconnectionforbike.Connectdb())
                {
                    conn.Open();

                    // Optional: Check if email or username already exists
                    string checkQuery = "SELECT COUNT(*) FROM register WHERE username = @username OR email = @email";
                    using (SqlCommand checkCmd = new SqlCommand(checkQuery, conn))
                    {
                        checkCmd.Parameters.AddWithValue("@username", username);
                        checkCmd.Parameters.AddWithValue("@email", email);

                        int exists = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (exists > 0)
                        {
                            MessageBox.Show("Username or email already exists.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    // Insert the new user
                    string insertQuery = "INSERT INTO register (username, email, password) VALUES (@username, @email, @password)";
                    using (SqlCommand cmd = new SqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@email", email);
                        cmd.Parameters.AddWithValue("@password", password);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Registration successful!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Go to login form
                    Form1 FO = new Form1();
                    FO.Show();
                    this.Hide();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }


        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
          
        }

        private void regbtn_Click_1(object sender, EventArgs e)
        {
           
        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void usernamebox_TextChanged(object sender, EventArgs e)
        {

        }

        private void clrbtn_Click_1(object sender, EventArgs e)
        {
            usernamebox.Text = "";
            regemailbox.Text = "";
            regpassbox.Text = "";

        }

        private void label5_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
