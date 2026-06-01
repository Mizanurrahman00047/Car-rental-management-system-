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
    public partial class ForgetPassword : Form
    {
        private string connectionString = "Data Source=DESKTOP-FPE0CR7\\SQLEXPRESS;Initial Catalog=CarRentalDB;Integrated Security=True;Encrypt=False";
        public ForgetPassword()
        {
            InitializeComponent();
        }
        

        private void Donebtn_Click(object sender, EventArgs e)
        {
            string username = Usernamebox.Text;
            string newPassword = Newpassbox.Text;

            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("All fields are required.");
                return;
            }

           

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    // Check if the username exists
                    string checkQuery = "SELECT COUNT(1) FROM Users WHERE Username = @Username";
                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@Username", username);
                        int count = Convert.ToInt32(checkCommand.ExecuteScalar());

                        if (count == 1)
                        {
                            // Update the password
                            string updateQuery = "UPDATE Users SET Password = @Password WHERE Username = @Username";
                            using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection))
                            {
                                updateCommand.Parameters.AddWithValue("@Username", username);
                                updateCommand.Parameters.AddWithValue("@Password", newPassword);
                                updateCommand.ExecuteNonQuery();
                            }

                            MessageBox.Show("Password updated successfully!");
                            Login login = new Login();
                            login.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Username does not exist.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }
    }
}
