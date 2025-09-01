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
using static System.Windows.Forms.AxHost;

namespace WindowsFormsApp1
{
    public partial class cus : Form
    {
        public cus()
        {
            InitializeComponent();
            
            LoadCustomerData();


        }

        private void LoadCustomerData()
        {
            try
            {
                using (SqlConnection con = dbconnectionforbike.Connectdb())
                {
                    string query = "SELECT customername AS [Customer Name], customerphone AS [Phone Number], nic AS [NIC] FROM rentaltable";
                    SqlDataAdapter adapter = new SqlDataAdapter(query, con);
                    DataTable dt = new DataTable();
                    adapter.Fill(dt);
                    dataGridViewCustomers.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading customer data: " + ex.Message);
            }
        }

        private void DELETEbtn_Click(object sender, EventArgs e)
        {
            

        }

        private void UPDATEbtn_Click(object sender, EventArgs e)
        {
            


        }

        private void ADDbtn_Click(object sender, EventArgs e)
        {
            

        }

        private void BTTN_Click(object sender, EventArgs e)
        {
            dash d = new dash();
            d.Show();
            this.Hide();

        }

        public void displaydata()
        {
            var conn = dbconnectionforbike.Connectdb();

            try
            {
                conn.Open();
                string query = "SELECT * FROM costomerdetails";
                SqlDataAdapter adapter = new SqlDataAdapter(query, conn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridViewCustomers.DataSource = dt;


            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading data: " + ex.Message);
            }
        }

        private void cosdatagv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            dash das = new dash();
            das.Show();
            this.Close();
        }
    }
}
