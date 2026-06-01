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

    public partial class DriverDetailsManage : Form
    {
        private string connectionString = "Data Source=DESKTOP-FPE0CR7\\SQLEXPRESS;Initial Catalog=CarRentalDB;Integrated Security=True;Encrypt=False";
        public DriverDetailsManage()
        {
            InitializeComponent();
            LoadDriversDetails();

        }

        private void LoadDriversDetails()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT FullName, Age, Phone, Address FROM Drivers";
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

        private void Editbtn_Click(object sender, EventArgs e)
        {
            string username = Usernamebox.Text;
            string fullName = Fullnamebox.Text;
            string age = Agebox.Text;
            string phone = Phonebox.Text;
            string address = Addressbox.Text;
            string password = Passwordbox.Text;

            // Validate inputs
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) ||
                string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone) ||
                string.IsNullOrWhiteSpace(address) || string.IsNullOrWhiteSpace(age))
            {
                MessageBox.Show("All fields are required, and age must be a valid number.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Check if the username exists in the database
                    string checkUserQuery = "SELECT COUNT(1) FROM Drivers WHERE Username = @Username";
                    using (SqlCommand checkUserCommand = new SqlCommand(checkUserQuery, connection))
                    {
                        checkUserCommand.Parameters.AddWithValue("@Username", username);
                        int userExists = Convert.ToInt32(checkUserCommand.ExecuteScalar());

                        if (userExists == 0)
                        {
                            MessageBox.Show("Username does not exist.");
                            return;
                        }
                    }

                    // Verify the password
                    string verifyPasswordQuery = "SELECT Password FROM Drivers WHERE Username = @Username";
                    string storedPassword = string.Empty;
                    using (SqlCommand verifyPasswordCommand = new SqlCommand(verifyPasswordQuery, connection))
                    {
                        verifyPasswordCommand.Parameters.AddWithValue("@Username", username);
                        storedPassword = verifyPasswordCommand.ExecuteScalar()?.ToString();
                    }

                    if (storedPassword != password)
                    {
                        MessageBox.Show("Incorrect password.");
                        return;
                    }

                    // Update driver details
                    string updateQuery = "UPDATE Drivers SET FullName = @FullName, Age = @Age, Phone = @Phone, Address = @Address WHERE Username = @Username";
                    using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@FullName", fullName);
                        updateCommand.Parameters.AddWithValue("@Age", age);
                        updateCommand.Parameters.AddWithValue("@Phone", phone);
                        updateCommand.Parameters.AddWithValue("@Address", address);
                        updateCommand.Parameters.AddWithValue("@Username", username);

                        updateCommand.ExecuteNonQuery();
                    }

                    MessageBox.Show("Driver details updated successfully.");
                    ClearFields();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void ClearFields()
        {
            Usernamebox.Clear();
            Fullnamebox.Clear();
            Agebox.Clear();
            Phonebox.Clear();
            Addressbox.Clear();
            Passwordbox.Clear();
        }

        private void Backbtn_Click(object sender, EventArgs e)
        {
            DriverDashBoard driverDashBoard = new DriverDashBoard();
            driverDashBoard.Show();
            this.Hide();
        }
    }
}
    

