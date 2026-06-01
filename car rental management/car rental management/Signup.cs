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
    public partial class Signup : Form
    {
        string connectionString = "Data Source=DESKTOP-FPE0CR7\\SQLEXPRESS;Initial Catalog=CarRentalDB;Integrated Security=True;Encrypt=False";
        public Signup()
        {
            InitializeComponent();
        }

        private void Backbtn_Click(object sender, EventArgs e)
        {
            Login login= new Login();
            login.Show();
            this.Hide();
        }
        private void ClearSignupInputs()
        {
            Fullnamebox.Clear();
            Emailbox.Clear();
            Phonebox.Clear();
            Usernamebox.Clear();
            Passwordbox.Clear();
        }


        private void Createbtn_Click(object sender, EventArgs e)
        {
            SqlConnection con = new SqlConnection(connectionString);

            string FullName = Fullnamebox.Text;
            string Email = Emailbox.Text;
            string Phone = Phonebox.Text;
            string Username = Usernamebox.Text;
            string Password = Passwordbox.Text;

            if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Phone) ||
                string.IsNullOrWhiteSpace(Username) || string.IsNullOrWhiteSpace(Password))
            {
                MessageBox.Show("All fields are required.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "INSERT INTO Users (FullName, Email, Phone, Username, Password) VALUES (@FullName, @Email, @Phone, @Username, @Password)";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@FullName", FullName);
                        command.Parameters.AddWithValue("@Email", Email);
                        command.Parameters.AddWithValue("@Phone", Phone);
                        command.Parameters.AddWithValue("@Username", Username);
                        command.Parameters.AddWithValue("@Password", Password);

                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Account created successfully!");
                    ClearSignupInputs();

                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }
    }
}
