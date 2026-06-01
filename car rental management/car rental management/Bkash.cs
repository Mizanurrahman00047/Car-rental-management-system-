using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace car_rental_management
{
    public partial class Bkash : Form
    {
        private string connectionString = "Data Source=DESKTOP-FPE0CR7\\SQLEXPRESS;Initial Catalog=CarRentalDB;Integrated Security=True;Encrypt=False";
        private string reg;

        public Bkash(string regNumber)
        {
            InitializeComponent();
            reg = regNumber;

        }

        private void Paybtn_Click(object sender, EventArgs e)
        {
            if (decimal.TryParse(Amountbox.Text, out decimal enteredAmount))
            {
                using (SqlConnection connection = new SqlConnection(connectionString))
                {
                    try
                    {
                        connection.Open();

                        string priceQuery = "SELECT Price FROM Cars WHERE Reg = @Reg";
                        decimal carPrice;
                        using (SqlCommand command = new SqlCommand(priceQuery, connection))
                        {
                            command.Parameters.AddWithValue("@Reg", reg);
                            carPrice = Convert.ToDecimal(command.ExecuteScalar());
                        }

                        if (enteredAmount == carPrice)
                        {
                            string updateQuery = "UPDATE Cars SET Status = 'Booked' WHERE Reg = @Reg";
                            using (SqlCommand command = new SqlCommand(updateQuery, connection))
                            {
                                command.Parameters.AddWithValue("@Reg", reg);
                                command.ExecuteNonQuery();
                            }

                            MessageBox.Show("Payment successful! Returning to booking page...");
                            BookCar bookCar = new BookCar();
                            bookCar.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Amount does not match the car price. Please try again.");
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error: {ex.Message}");
                    }
                }
            }
            else
            {
                MessageBox.Show("Please enter a valid amount.");
            }
        }

        private void Backbtn_Click(object sender, EventArgs e)
        {
            Payment payment = new Payment(reg);
            payment.Show();
            this.Hide();


        }
    }
}

