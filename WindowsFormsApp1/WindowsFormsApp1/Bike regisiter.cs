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

namespace WindowsFormsApp1
{
    public partial class car_regisiter : Form
    {
        public car_regisiter()
        {
            InitializeComponent();
           // Autono();
           // load();
        }
         /*SqlConnection con = new SqlConnection ("Data Soure = DESKTOP-CD6VS9J\\SQLEXPRESS" );
        //SqlCommand cmd;
        //SqlDataReader dr;
        //string proid;
        //string sql;
        //bool  Mode = true ;
        con . Open();
        public void Autono()
        {
            sql = "select regno from Bikereg order by regno desc";
            cmd = new SqlCommand(sql ,con );
            con.Open();
            dr = cmd.ExecuteReader();

            if (dr.Read())
            {
                int id = int.Parse(dr[0].ToString()) +1 ;
                proid = id.ToString("00001");


            }
            else if (Convert.IsDBNull(dr))
            {
                proid = ("00001");
            }

            else
            {
                proid = ("00001");
            }

            txtregno.Text = proid.ToString();
            con . Close();

        }

        public void load()
        {
            sql = "select * from Bikereg";
            cmd = new SqlCommand(sql, con);
            con.Open();
            dr = cmd.ExecuteReader();
            dataGridView1.Rows.Clear();


            while ( dr. Read())
            {
                dataGridView1.Rows.Add(dr[0], dr[1], dr[2], dr[3]);
            }
            con.Close();
        }*/


        private void button3_Click(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void car_regisiter_Load(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(@"Data Soure = DESKTOP-CD6VS9J\\SQLEXPRESS; Catalog = Bikereg;Intergrated Security =True ");

            con.Open();

            String SQL = "INSERT INTO Bikereg ( regno,make,model,available) VALUES ('" + regnobox.Text + "',' " + makebox.Text + " ',' " + modelbox.Text + "',+' " + avlbox.Text + " ')";

            SqlCommand cmd = new SqlCommand(SQL, con);

            /*string regno = regnobox.Text;
            string make = makebox.Text;
            string model = modelbox.Text;
            string aval = avlbox.SelectedItem.ToString();*/

           int rowscount =  cmd.ExecuteNonQuery();

            if (rowscount>0)
            {
                MessageBox.Show("data insert ok");
            }
            else
            {
                MessageBox.Show("NO");
            }

                con.Close();
        }



            /*if (Mode == true)
            {
                sql = "insert into  Bikereg (regno,make,model,available) values(@regno,@make,@model,@available)";
                con .Open();
                cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@regno", regno);
                cmd.Parameters.AddWithValue("@make", make);
                cmd.Parameters.AddWithValue("@model", model);
                cmd.Parameters.AddWithValue("@available",aval);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Record add");
                
            }
            else
            {

            }

            con.Close();




        }*/

        private void txtregno_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
