using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using Microsoft.Reporting.WinForms;
using System.Data.SqlClient;
using System.Data;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class Report : Form
    {
        public Report()
        {
            InitializeComponent();

            SqlConnection con = dbconnectionforbike.Connectdb();

            SqlCommand cmd = new SqlCommand(@"
        SELECT 
            customername,
            customerphone,
            nic,
            rentalpriceperday,
            depositpaid,
            rentaldate,
            returndate,
            bikename,
            DATEDIFF(day, rentaldate, returndate) AS Days,
            (rentalpriceperday * DATEDIFF(day, rentaldate, returndate)) AS TotalAmount,
            (rentalpriceperday * DATEDIFF(day, rentaldate, returndate)) - depositpaid AS BalanceAmount
        FROM rentaltable", con);

            SqlDataAdapter da = new SqlDataAdapter(cmd);
            DataTable dt = new DataTable();
            da.Fill(dt);

            ReportDataSource rds = new ReportDataSource("RentalData", dt); // RentalData = DataTable name in DataSet
            reportViewer1.LocalReport.ReportPath = "RentalReport.rdlc";
            reportViewer1.LocalReport.DataSources.Clear();
            reportViewer1.LocalReport.DataSources.Add(rds);
            reportViewer1.RefreshReport();
        }

        private void Report_Load(object sender, EventArgs e)
        {

            this.reportViewer1.RefreshReport();
        }
    }
}
