using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using System.Security.Cryptography;




namespace WindowsFormsApp1
{
    public partial class Bike : Form
    {
        public Bike()
        {
            InitializeComponent();
            displaydata();
            addbtn.Click += Addbtn_Click;
            updatebtn.Click += Updatebtn_Click;
            Deletebtn.Click += Deletebtn_Click;
 
        }

     

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            var cosid = bikeboxid.Text;

            if (IsEmpty())
            {
                MessageBox.Show("error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                var conn = dbconnectionforbike.Connectdb();
                conn.Open();
                string quary = "DELETE FROM bikedetails WHERE bikeid = '" + cosid + "'";
                SqlCommand cmd = new SqlCommand(quary, conn);
                cmd.ExecuteNonQuery();
                displaydata();
                MessageBox.Show("Customer details successfully deleted");
                conn.Close();

            }
        }

        private void Updatebtn_Click(object sender, EventArgs e)
        {
            var cosid = bikeboxid.Text;
            var cosname = makeBox.Text;
            var cosaddd = modelBox.Text;
            var cosmobile = avelBox.SelectedItem.ToString();

            if (IsEmpty())
            {
                MessageBox.Show("error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

           
            else
            {
                var conn = dbconnectionforbike.Connectdb();
                conn.Open();
                string query = "UPDATE bikedetails SET madeid = '" + cosname + "', model = '" + cosaddd + "', availablebike = '" + cosmobile + "' WHERE bikeid = '" + cosid + "'";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.ExecuteNonQuery();
                displaydata();
                MessageBox.Show("Customer details successfully updated");
                conn.Close();

            }
        }

        public bool IsEmpty()
        {
            if (bikeboxid.Text =="" || makeBox.Text == "" || modelBox.Text ==""||avelBox.SelectedIndex == -1)
            {
                return true;


            }

            else
            {

                return false;

            }

        }

        private void Addbtn_Click(object sender, EventArgs e)
        {
            var cosid = bikeboxid.Text;
            var cosname = makeBox.Text;
            var cosaddd = modelBox.Text;
            var cosmobile = avelBox.Text.ToString();

            if (IsEmpty())
            {
                MessageBox.Show("error", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            else
            {

                var conn = dbconnectionforbike.Connectdb();
                conn.Open();
                string quary = "INSERT INTO bikedetails VALUES('" + cosid + "','" + cosname + "','" + cosaddd + "','" + cosmobile + "')";
                SqlCommand cmd = new SqlCommand(quary, conn);
                cmd.ExecuteNonQuery();
                displaydata();
                MessageBox.Show(" bike details added successflly saved");
                conn.Close();
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void savebtn_Click(object sender, EventArgs e  )
        {
           
             




        }

        public void displaydata()
        {
            var conn = dbconnectionforbike.Connectdb();

            try
            {
                conn.Open();
                string query = "SELECT * FROM bikedetails";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                bikegridview.DataSource = dt;


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void bikebox_TextChanged(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            dash d = new dash();
            d.Show();
            this.Hide();
        }

        private void bikegridview_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex != -1)
            {

                DataGridViewRow row = bikegridview.Rows[e.RowIndex];
                bikeboxid.Text = row.Cells[0].Value.ToString();
                makeBox.Text = row.Cells[1].Value.ToString();
                modelBox.Text = row.Cells[2].Value.ToString();
                avelBox.Text = row.Cells[3].Value.ToString();


            }
        }

        private void updatebtn_Click_1(object sender, EventArgs e)
        {

        }
    }
}
