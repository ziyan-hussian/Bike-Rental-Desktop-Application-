using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WindowsFormsApp1
{
public class dbconnectionforbike
    {
        private static string connectionString = @"Data Source=DESKTOP-S9J7TU2\SQLEXPRESS Catalog=Bikesystem; Integrated Security=True";

        public static SqlConnection Connectdb()
        {

            return new SqlConnection(connectionString);
        }
    }
}
