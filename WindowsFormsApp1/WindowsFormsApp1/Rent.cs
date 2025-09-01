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
    public partial class Rent : Form
    {
        public Rent()
        {
            InitializeComponent();
            //displayBikename();
            LoadBikeNames();
            ShowData();
        }

        

        private void Bckbtn_Click(object sender, EventArgs e)
        {
            dash dash = new dash();
            dash.Show();
            this.Hide();
        }

        private void RentalForm_Load(object sender, EventArgs e)
        {
            LoadBikeNames();
            ShowData(); // Optional: show existing rentals in DataGridView
        }

        private void LoadBikeNames()
        {
            try
            {
                SqlConnection con = dbconnectionforbike.Connectdb();
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT BikeName FROM bikeregister", con);
                SqlDataReader dr = cmd.ExecuteReader();
                comboBoxBikeName.Items.Clear(); // Clear old items if any

                while (dr.Read())
                {
                    comboBoxBikeName.Items.Add(dr["BikeName"].ToString());
                }

                con.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading bike names: " + ex.Message);
            }
        }


        private void Rentclrbtn_Click(object sender, EventArgs e)
        {
            
         
        }

        private void ADDbtn_Click(object sender, EventArgs e)
        {


        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        /*public void displayBikename()
        {
            SqlConnection con = dbconnectionforbike.Connectdb();
            con.Open();
            SqlCommand cmd = new SqlCommand("SELECT model FROM bikedetails", con);
            SqlDataReader dr = cmd.ExecuteReader();
            while (dr.Read())
            {
                comboBoxBikeName.Items.Add(dr["model"].ToString());
            }
            con.Close();
        }*/

        private void button1_Click(object sender, EventArgs e)
        {
            
        }

        private void ADDbtn_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCustomerName.Text) || txtCustomerName.Text.Length > 12 ||
        string.IsNullOrWhiteSpace(txtPhone.Text) || txtPhone.Text.Length > 10 ||
        string.IsNullOrWhiteSpace(txtNIC.Text) || txtNIC.Text.Length > 12 ||
        string.IsNullOrWhiteSpace(txtRentalPrice.Text) ||
        string.IsNullOrWhiteSpace(txtDeposit.Text) ||
        comboBoxBikeName.SelectedItem == null)
            {
                MessageBox.Show("Please fill all fields correctly.");
                return;
            }

            SqlConnection con = dbconnectionforbike.Connectdb();
            con.Open();

            // Check if NIC already exists
            SqlCommand checkCmd = new SqlCommand("SELECT COUNT(*) FROM rentaltable WHERE nic = @nic", con);
            checkCmd.Parameters.AddWithValue("@nic", txtNIC.Text);
            int exists = (int)checkCmd.ExecuteScalar();

            if (exists > 0)
            {
                MessageBox.Show("Customer with this NIC already exists.");
                con.Close();
                return;
            }

            // Calculate bill
            DateTime rentDate = dateTimePickerRental.Value;
            DateTime returnDate = dateTimePickerReturn.Value;
            int days = (returnDate - rentDate).Days;
            if (days <= 0)
            {
                MessageBox.Show("Return date must be after rental date.");
                return;
            }

            double rentalPrice = Convert.ToDouble(txtRentalPrice.Text);
            double deposit = Convert.ToDouble(txtDeposit.Text);
            double total = (days * rentalPrice) - deposit;

            // Insert data
            SqlCommand cmd = new SqlCommand("INSERT INTO rentaltable VALUES (@name, @phone, @nic, @price, @deposit, @rdate, @returndate, @bikename)", con);
            cmd.Parameters.AddWithValue("@name", txtCustomerName.Text);
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@nic", txtNIC.Text);
            cmd.Parameters.AddWithValue("@price", txtRentalPrice.Text);
            cmd.Parameters.AddWithValue("@deposit", txtDeposit.Text);
            cmd.Parameters.AddWithValue("@rdate", rentDate.ToShortDateString());
            cmd.Parameters.AddWithValue("@returndate", returnDate.ToShortDateString());
            cmd.Parameters.AddWithValue("@bikename", comboBoxBikeName.SelectedItem.ToString());
            cmd.ExecuteNonQuery();

            // Show bill
            richTextBoxBill.Text =
    "--------------------------------------------\n" +
    "           BIKE RENTAL SYSTEM (PVT) LTD\n" +
    "           123 Main Street, Colombo, SL\n" +
    "           Phone: +94 77 123 4567\n" +
    "--------------------------------------------\n\n" +

    $"Date: {DateTime.Now.ToString("dd/MM/yyyy hh:mm tt")}\n\n" +
    $"Customer Name   : {txtCustomerName.Text}\n" +
    $"Phone Number    : {txtPhone.Text}\n" +
    $"NIC Number      : {txtNIC.Text}\n\n" +

    $"Bike Name       : {comboBoxBikeName.SelectedItem}\n" +
    $"Rental Date     : {dateTimePickerRental.Value.ToString("dd/MM/yyyy")}\n" +
    $"Return Date     : {dateTimePickerReturn.Value.ToString("dd/MM/yyyy")}\n" +
    $"Total Days      : {days} Day(s)\n" +
    $"Rate per Day    : Rs. {rentalPrice}.00\n" +
    $"Deposit Paid    : Rs. {deposit}.00\n" +
    "--------------------------------------------\n" +
    $"Total To Pay    : Rs. {total}.00\n" +
    "--------------------------------------------\n\n" +

    "          Thank you for choosing us!\n" +
    "        Ride safe and come again soon!\n";


            MessageBox.Show("Rental Added Successfully");
            ClearFormFields();
            con.Close();
            ShowData();
        }

        private void UPDATEbtn_Click(object sender, EventArgs e)
        {
            SqlConnection con = dbconnectionforbike.Connectdb();
            con.Open();

            SqlCommand cmd = new SqlCommand("UPDATE rentaltable SET customername=@name, customerphone=@phone, rentalpriceperday=@price, depositpaid=@deposit, rentaldate=@rdate, returndate=@returndate, bikename=@bikename WHERE nic=@nic", con);
            cmd.Parameters.AddWithValue("@name", txtCustomerName.Text);
            cmd.Parameters.AddWithValue("@phone", txtPhone.Text);
            cmd.Parameters.AddWithValue("@price", txtRentalPrice.Text);
            cmd.Parameters.AddWithValue("@deposit", txtDeposit.Text);
            cmd.Parameters.AddWithValue("@rdate", dateTimePickerRental.Value.ToShortDateString());
            cmd.Parameters.AddWithValue("@returndate", dateTimePickerReturn.Value.ToShortDateString());
            cmd.Parameters.AddWithValue("@bikename", comboBoxBikeName.SelectedItem.ToString());
            cmd.Parameters.AddWithValue("@nic", txtNIC.Text);
            cmd.ExecuteNonQuery();
            con.Close();

            MessageBox.Show("Updated Successfully");
            ClearFormFields();

            ShowData();
        }

        private void DELETEbtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNIC.Text))
            {
                MessageBox.Show("Enter NIC to delete record.");
                return;
            }

            SqlConnection con = dbconnectionforbike.Connectdb();
            con.Open();
            SqlCommand cmd = new SqlCommand("DELETE FROM rentaltable WHERE nic = @nic", con);
            cmd.Parameters.AddWithValue("@nic", txtNIC.Text);
            int rows = cmd.ExecuteNonQuery();
            con.Close();

            if (rows > 0)
            {
                MessageBox.Show("Deleted Successfully");
                ShowData();
            }
            else
            {
                MessageBox.Show("NIC not found");
            }
        }

        private void ShowData()
        {
            SqlConnection con = dbconnectionforbike.Connectdb();

            string query = @"SELECT customername, customerphone,nic,rentalpriceperday,depositpaid,rentaldate,returndate,bikename,
            DATEDIFF(day, rentaldate, returndate) AS Days,(rentalpriceperday * DATEDIFF(day, rentaldate, returndate)) AS TotalAmount,
            (rentalpriceperday * DATEDIFF(day, rentaldate, returndate)) - depositpaid AS BalanceAmount
            FROM rentaltable";

            SqlDataAdapter da = new SqlDataAdapter(query, con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }



        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                txtCustomerName.Text = row.Cells["customername"].Value.ToString();
                txtPhone.Text = row.Cells["customerphone"].Value.ToString();
                txtNIC.Text = row.Cells["nic"].Value.ToString();
                txtRentalPrice.Text = row.Cells["rentalpriceperday"].Value.ToString();
                txtDeposit.Text = row.Cells["depositpaid"].Value.ToString();
                dateTimePickerRental.Text = row.Cells["rentaldate"].Value.ToString();
                dateTimePickerReturn.Text = row.Cells["returndate"].Value.ToString();
                comboBoxBikeName.SelectedItem = row.Cells["bikename"].Value.ToString();

                // Calculate values
                int days = (dateTimePickerReturn.Value - dateTimePickerRental.Value).Days;
                decimal rentalPrice = decimal.TryParse(txtRentalPrice.Text, out rentalPrice) ? rentalPrice : 0;
                decimal deposit = decimal.TryParse(txtDeposit.Text, out deposit) ? deposit : 0;
                decimal total = (rentalPrice * days) - deposit;

                // Display bill
                richTextBoxBill.Text =
                    "--------------------------------------------\n" +
                    "           BIKE RENTAL SYSTEM (PVT) LTD\n" +
                    "           123 Main Street, Colombo, SL\n" +
                    "           Phone: +94 77 123 4567\n" +
                    "--------------------------------------------\n\n" +

                    $"Date: {DateTime.Now:dd/MM/yyyy hh:mm tt}\n\n" +
                    $"Customer Name   : {txtCustomerName.Text}\n" +
                    $"Phone Number    : {txtPhone.Text}\n" +
                    $"NIC Number      : {txtNIC.Text}\n\n" +

                    $"Bike Name       : {comboBoxBikeName.Text}\n" +
                    $"Rental Date     : {dateTimePickerRental.Value:dd/MM/yyyy}\n" +
                    $"Return Date     : {dateTimePickerReturn.Value:dd/MM/yyyy}\n" +
                    $"Total Days      : {days} Day(s)\n" +
                    $"Rate per Day    : Rs. {rentalPrice}.00\n" +
                    $"Deposit Paid    : Rs. {deposit}.00\n" +
                    "--------------------------------------------\n" +
                    $"Total To Pay    : Rs. {total}.00\n" +
                    "--------------------------------------------\n\n" +

                    "          Thank you for choosing us!\n" +
                    "        Ride safe and come again soon!\n";
            }
        }

        private void bckbtn_Click_1(object sender, EventArgs e)
        {
            dash das = new dash();
            das.Show();
            this.Close();
        }

        private void ClearFormFields()
        {
            // Clear TextBoxes
            txtCustomerName.Clear();
            txtPhone.Clear();
            txtNIC.Clear();
            txtRentalPrice.Clear();
            txtDeposit.Clear();

            // Reset ComboBox
            comboBoxBikeName.SelectedIndex = -1;

            // Reset DateTimePickers
            dateTimePickerRental.Value = DateTime.Now;
            dateTimePickerReturn.Value = DateTime.Now;

            // Clear RichTextBox
            richTextBoxBill.Clear();
        }


        private void clear_Click(object sender, EventArgs e)
        {
            ClearFormFields();
        }

        private void RPTBTN_Click(object sender, EventArgs e)
        {
            Report repo = new Report();
            repo.Show();
        }
    }
}
