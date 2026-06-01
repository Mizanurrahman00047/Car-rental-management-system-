using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace car_rental_management
{
    public partial class Payment : Form
    {
        private string connectionString = "Data Source=DESKTOP-FPE0CR7\\SQLEXPRESS;Initial Catalog=CarRentalDB;Integrated Security=True;Encrypt=False";
        private string reg;
        public Payment(string regNumber)
        {
            InitializeComponent();
            reg = regNumber;
        }

        private void Donebtn_Click(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();

                    string updateQuery = "UPDATE Cars SET Status = 'Booked' WHERE Reg = @Reg";
                    using (SqlCommand command = new SqlCommand(updateQuery, connection))
                    {
                        command.Parameters.AddWithValue("@Reg", reg);
                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Payment successful! Returning to booking page...");

                    BookCar bookCar = new BookCar();
                    bookCar.Show();
                    this.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void Backbtn_Click(object sender, EventArgs e)
        {
            BookCar bookCar = new BookCar();
            bookCar.Show();
            this.Close();
        }

        private void Bkashbtn_Click(object sender, EventArgs e)
        {
            Bkash bkash = new Bkash(reg);
            bkash.Show();
            this.Hide();
        }
    }
}
