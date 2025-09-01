using System;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class dash : Form
    {
        public dash()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //Car_registion car_registion = new Car_registion();
            //car_registion.Show();
            //his.Hide();
            registerbike bike = new registerbike();
            bike.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
            this.Hide();


        }

        private void button2_Click(object sender, EventArgs e)
        {
            cus cus = new cus();
            cus.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Rent Rent = new Rent();
            Rent.Show();
            this.Hide();

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
