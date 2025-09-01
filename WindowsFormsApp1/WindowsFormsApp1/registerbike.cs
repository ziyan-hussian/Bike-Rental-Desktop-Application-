using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class registerbike : Form
    {
        public registerbike()
        {
            InitializeComponent();
            LoadData();
        }

        private void ADDbtn_Click(object sender, EventArgs e)
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(bikenameTxt.Text) ||
    string.IsNullOrWhiteSpace(bikenoTxt.Text) ||
    string.IsNullOrWhiteSpace(colorTxt.Text) ||
    string.IsNullOrWhiteSpace(brandTxt.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check maximum allowed lengths
            if (bikenameTxt.Text.Length > 12)
            {
                MessageBox.Show("Bike Name cannot exceed 12 characters.");
                return;
            }

            if (bikenoTxt.Text.Length > 7)
            {
                MessageBox.Show("Bike Number cannot exceed 7 characters.");
                return;
            }

            if (colorTxt.Text.Length > 10)
            {
                MessageBox.Show("Color cannot exceed 10 characters.");
                return;
            }

            if (brandTxt.Text.Length > 10)
            {
                MessageBox.Show("Brand cannot exceed 10 characters.");
                return;
            }

            using (SqlConnection con = dbconnectionforbike.Connectdb())
            {
                con.Open();

                // Check if bike number already exists
                string checkQuery = "SELECT COUNT(*) FROM bikeregister WHERE bikeno = @bikeno";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@bikeno", bikenoTxt.Text);

                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    MessageBox.Show("Bike Number already exists in the table.", "Duplicate Entry", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Insert the new bike record
                string insertQuery = "INSERT INTO bikeregister (bikename, bikeno, color, brand, purchasedate) VALUES (@bikename, @bikeno, @color, @brand, @purchasedate)";
                SqlCommand insertCmd = new SqlCommand(insertQuery, con);
                insertCmd.Parameters.AddWithValue("@bikename", bikenameTxt.Text);
                insertCmd.Parameters.AddWithValue("@bikeno", bikenoTxt.Text);
                insertCmd.Parameters.AddWithValue("@color", colorTxt.Text);
                insertCmd.Parameters.AddWithValue("@brand", brandTxt.Text);
                insertCmd.Parameters.AddWithValue("@purchasedate", purchaseDatePicker.Value.ToString("yyyy-MM-dd"));

                insertCmd.ExecuteNonQuery();

                MessageBox.Show("Bike added successfully!");
                ClearInputs(); // Clear the form
                LoadData();    // Refresh DataGridView
            }
        }

        private void UPDATEbtn_Click(object sender, EventArgs e)
        {
            // Input validation
            if (string.IsNullOrWhiteSpace(bikenameTxt.Text) ||
    string.IsNullOrWhiteSpace(bikenoTxt.Text) ||
    string.IsNullOrWhiteSpace(colorTxt.Text) ||
    string.IsNullOrWhiteSpace(brandTxt.Text))
            {
                MessageBox.Show("Please fill in all fields.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Check maximum allowed lengths
            if (bikenameTxt.Text.Length > 12)
            {
                MessageBox.Show("Bike Name cannot exceed 12 characters.");
                return;
            }

            if (bikenoTxt.Text.Length > 7)
            {
                MessageBox.Show("Bike Number cannot exceed 7 characters. EX - XXX1111");
                return;
            }

            if (colorTxt.Text.Length > 10)
            {
                MessageBox.Show("Color cannot exceed 10 characters.");
                return;
            }

            if (brandTxt.Text.Length > 10)
            {
                MessageBox.Show("Brand cannot exceed 10 characters.");
                return;
            }

            string query = "UPDATE bikeregister SET bikename = @bikename, color = @color, brand = @brand, purchasedate = @purchasedate WHERE bikeno = @bikeno";

            using (SqlConnection con = dbconnectionforbike.Connectdb())
            {
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@bikename", bikenameTxt.Text);
                cmd.Parameters.AddWithValue("@color", colorTxt.Text);
                cmd.Parameters.AddWithValue("@brand", brandTxt.Text);
                cmd.Parameters.AddWithValue("@purchasedate", purchaseDatePicker.Value.ToString("yyyy-MM-dd"));
                cmd.Parameters.AddWithValue("@bikeno", bikenoTxt.Text);

                con.Open();
                try
                {
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Bike updated successfully.");
                        ClearInputs();
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Bike not found.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void DELETEbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(bikenoTxt.Text))
            {
                MessageBox.Show("Enter bike number to delete.");
                return;
            }

            string query = "DELETE FROM bikeregister WHERE bikeno = @bikeno";

            using (SqlConnection con = dbconnectionforbike.Connectdb())
            {
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@bikeno", bikenoTxt.Text);

                con.Open();
                try
                {
                    int rows = cmd.ExecuteNonQuery();
                    if (rows > 0)
                    {
                        MessageBox.Show("Bike deleted successfully.");
                        ClearInputs();
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Bike not found.");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        private void LoadData()
        {
            using (SqlConnection con = dbconnectionforbike.Connectdb())
            {
                string query = "SELECT * FROM bikeregister";
                SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                bikeGridView.DataSource = dt;
            }
        }

        private void bikeGridView_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = bikeGridView.Rows[e.RowIndex];
                bikenameTxt.Text = row.Cells["bikename"].Value.ToString();
                bikenoTxt.Text = row.Cells["bikeno"].Value.ToString();
                colorTxt.Text = row.Cells["color"].Value.ToString();
                brandTxt.Text = row.Cells["brand"].Value.ToString();
                purchaseDatePicker.Value = DateTime.Parse(row.Cells["purchasedate"].Value.ToString());
            }
        }

        private void ClearInputs()
        {
            bikenameTxt.Text = "";
            bikenoTxt.Text = "";
            colorTxt.Text = "";
            brandTxt.Text = "";
            purchaseDatePicker.Value = DateTime.Now; // resets to current date and time
        }

        private void bckbtn_Click(object sender, EventArgs e)
        {
            dash das = new dash();
            das.Show();
            this.Close();
        }
    }
}
