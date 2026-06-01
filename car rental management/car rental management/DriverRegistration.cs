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
    
    public partial class DriverRegistration : Form
    {
        private string connectionString = "Data Source=DESKTOP-FPE0CR7\\SQLEXPRESS;Initial Catalog=CarRentalDB;Integrated Security=True;Encrypt=False";
        public DriverRegistration()
        {
            InitializeComponent();
        }

        private void ClearRegistrationInputs()
        {
            Fullnamebox.Clear();
            Agebox.Clear();
            Phonebox.Clear();
            Addressbox.Clear();
            Usernamebox.Clear();
            Passwordbox.Clear();
            Licencebox.Clear();
        }

        private void Registerbtn_Click(object sender, EventArgs e)
        {
            string fullName = Fullnamebox.Text;
            string age = Agebox.Text;
            string phone = Phonebox.Text;
            string address = Addressbox.Text;
            string username = Usernamebox.Text;
            string password = Passwordbox.Text;
            string drivingLicence = Licencebox.Text;

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(age) || string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(drivingLicence))
            {
                MessageBox.Show("All fields are required.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "INSERT INTO Drivers (FullName, Age, Phone, Address, Username, Password, DrivingLicence, Status) VALUES (@FullName, @Age, @Phone, @Address, @Username, @Password, @DrivingLicence, 'Available')";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FullName", fullName);
                        command.Parameters.AddWithValue("@Age", age);
                        command.Parameters.AddWithValue("@Phone", phone);
                        command.Parameters.AddWithValue("@Address", address);
                        command.Parameters.AddWithValue("@Username", username);
                        command.Parameters.AddWithValue("@Password", password);
                        command.Parameters.AddWithValue("@DrivingLicence", drivingLicence);

                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Registration successful!");
                    ClearRegistrationInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void Backbtn_Click(object sender, EventArgs e)
        {
            DriverLogin driverLogin = new DriverLogin();
            driverLogin.Show();
            this.Hide();
        }
    }
}
