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

namespace car_rental_management
{
    public partial class DriverDetails : Form
    {
        private string connectionString = "Data Source=DESKTOP-FPE0CR7\\SQLEXPRESS;Initial Catalog=CarRentalDB;Integrated Security=True;Encrypt=False";
        public DriverDetails()
        {
            InitializeComponent();
            LoadBookingDetails();
        }

        private void LoadBookingDetails()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string query = "SELECT FullName, Age, Phone, Address, Username, Password, DrivingLicence FROM Drivers";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView1.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void Backbtn_Click(object sender, EventArgs e)
        {
            DashBoard dashBoard = new DashBoard();
            dashBoard.Show();
            this.Hide();
        }
    }
}
