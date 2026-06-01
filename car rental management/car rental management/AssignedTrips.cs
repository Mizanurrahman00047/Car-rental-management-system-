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
    public partial class AssignedTrips : Form
    {
        private string connectionString = "Data Source=DESKTOP-FPE0CR7\\SQLEXPRESS;Initial Catalog=CarRentalDB;Integrated Security=True;Encrypt=False";
        public AssignedTrips()
        {
            InitializeComponent();
            LoadAvailableDrivers();
        }

        private void LoadAvailableDrivers()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT FullName, Status, AssignedCar FROM Drivers";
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

        private void Assignbtn_Click(object sender, EventArgs e)
        {
            string reg = Regbox.Text;
            string username = Usernamebox.Text;
            string password = Passwordbox.Text;

            if (string.IsNullOrWhiteSpace(reg) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
            {
                MessageBox.Show("All fields are required.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Check if the car with the given Reg is booked
                    string carQuery = "SELECT Status FROM Cars WHERE Reg = @Reg";
                    string carStatus;
                    using (SqlCommand carCommand = new SqlCommand(carQuery, connection))
                    {
                        carCommand.Parameters.AddWithValue("@Reg", reg);
                        carStatus = carCommand.ExecuteScalar()?.ToString();
                    }

                    if (carStatus != "Booked")
                    {
                        MessageBox.Show("The car is not booked or does not exist.");
                        return;
                    }

                    // Check if the username and password are correct
                    string driverQuery = "SELECT Status, AssignedCar FROM Drivers WHERE Username = @Username AND Password = @Password";
                    string driverStatus = null;
                    string assignedCar = null;
                    using (SqlCommand driverCommand = new SqlCommand(driverQuery, connection))
                    {
                        driverCommand.Parameters.AddWithValue("@Username", username);
                        driverCommand.Parameters.AddWithValue("@Password", password);

                        using (SqlDataReader reader = driverCommand.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                driverStatus = reader["Status"]?.ToString();
                                assignedCar = reader["AssignedCar"]?.ToString();
                            }
                        }
                    }

                    if (driverStatus == null)
                    {
                        MessageBox.Show("Invalid driver credentials.");
                        return;
                    }

                    if (driverStatus == "Assigned")
                    {
                        MessageBox.Show($"The driver is already assigned to car: {assignedCar}.");
                        return;
                    }

                    // Update driver status and assign the car
                    string updateDriverQuery = "UPDATE Drivers SET Status = 'Assigned', AssignedCar = @Reg WHERE Username = @Username";
                    using (SqlCommand updateDriverCommand = new SqlCommand(updateDriverQuery, connection))
                    {
                        updateDriverCommand.Parameters.AddWithValue("@Reg", reg);
                        updateDriverCommand.Parameters.AddWithValue("@Username", username);
                        updateDriverCommand.ExecuteNonQuery();
                    }

                    MessageBox.Show("Driver assigned successfully!");
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void Backbtn_Click(object sender, EventArgs e)
        {
            DriverDashBoard driverDashBoard = new DriverDashBoard();
            driverDashBoard.Show();
            this.Hide();
        }
    }
}
