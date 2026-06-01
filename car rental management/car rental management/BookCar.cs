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
    public partial class BookCar : Form
    {
        private string connectionString = "Data Source=DESKTOP-FPE0CR7\\SQLEXPRESS;Initial Catalog=CarRentalDB;Integrated Security=True;Encrypt=False";
        public BookCar()
        {
            InitializeComponent();
            LoadAvailableCars();
        }

        private void LoadAvailableCars()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT Reg, Brand, Model, Price, Status FROM Cars";
                    using (SqlDataAdapter adapter = new SqlDataAdapter(query, connection))
                    {
                        DataTable dataTable = new DataTable();
                        adapter.Fill(dataTable);
                        dataGridView.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }


        private void Proceedbtn_Click(object sender, EventArgs e)
        {
            string reg = Regbox.Text;
            string customerName = Customernamebox.Text;
            string address = Addressbox.Text;
            string phone = Phonebox.Text;
            DateTime fromDate = FromdateTimePicker.Value;
            DateTime toDate = TodateTimePicker.Value;

            if (string.IsNullOrWhiteSpace(reg) || string.IsNullOrWhiteSpace(customerName) || string.IsNullOrWhiteSpace(address) ||
                string.IsNullOrWhiteSpace(phone))
            {
                MessageBox.Show("All fields are required.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string checkQuery = "SELECT COUNT(1) FROM Cars WHERE Reg = @Reg AND Status = 'Available'";
                    using (SqlCommand checkCommand = new SqlCommand(checkQuery, connection))
                    {
                        checkCommand.Parameters.AddWithValue("@Reg", reg);
                        int count = Convert.ToInt32(checkCommand.ExecuteScalar());

                        if (count == 0)
                        {
                            MessageBox.Show("The selected car is not available.");
                            return;
                        }
                    }

                    string bookingQuery = "INSERT INTO Bookings (Reg, CustomerName, Address, Phone, FromDate, ToDate) VALUES (@Reg, @CustomerName, @Address, @Phone, @FromDate, @ToDate)";
                    using (SqlCommand bookingCommand = new SqlCommand(bookingQuery, connection))
                    {
                        bookingCommand.Parameters.AddWithValue("@Reg", reg);
                        bookingCommand.Parameters.AddWithValue("@CustomerName", customerName);
                        bookingCommand.Parameters.AddWithValue("@Address", address);
                        bookingCommand.Parameters.AddWithValue("@Phone", phone);
                        bookingCommand.Parameters.AddWithValue("@FromDate", fromDate);
                        bookingCommand.Parameters.AddWithValue("@ToDate", toDate);

                        bookingCommand.ExecuteNonQuery();
                    }

                    string updateQuery = "UPDATE Cars SET Status = 'Booked' WHERE Reg = @Reg";
                    using (SqlCommand updateCommand = new SqlCommand(updateQuery, connection))
                    {
                        updateCommand.Parameters.AddWithValue("@Reg", reg);
                        updateCommand.ExecuteNonQuery();
                    }

                    MessageBox.Show("Booking successful! Redirecting to payment page...");

                    Payment payment = new Payment(reg);
                    payment.Show();
                    this.Hide();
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
            this.Close();
        }
    }
    }

