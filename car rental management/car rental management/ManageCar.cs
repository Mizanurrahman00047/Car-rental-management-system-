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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace car_rental_management
{
    public partial class ManageCar : Form
    {
        private string connectionString = "Data Source=DESKTOP-FPE0CR7\\SQLEXPRESS;Initial Catalog=CarRentalDB;Integrated Security=True;Encrypt=False";
        public ManageCar()
        {
            InitializeComponent();
        }
        private void ClearInputs()
        {
            Regbox.Clear();
            Brandbox.Clear();
            Modelbox.Clear();
            Pricebox.Clear();
        }

        private void LoadData()
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "SELECT Reg, Brand, Model, Price FROM Cars";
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

        private void Addbtn_Click(object sender, EventArgs e)
        {
            string reg = Regbox.Text;
            string brand = Brandbox.Text;
            string model = Modelbox.Text;
            string price = Pricebox.Text;

            if (string.IsNullOrWhiteSpace(reg) || string.IsNullOrWhiteSpace(brand) || string.IsNullOrWhiteSpace(model) || string.IsNullOrWhiteSpace(price))
            {
                MessageBox.Show("All fields are required.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "INSERT INTO Cars (Reg, Brand, Model, Price, Status) VALUES (@Reg, @Brand, @Model, @Price, 'Available')";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Reg", reg);
                        command.Parameters.AddWithValue("@Brand", brand);
                        command.Parameters.AddWithValue("@Model", model);
                        command.Parameters.AddWithValue("@Price", price);
                        

                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Car added successfully!");
                    LoadData();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void Editbtn_Click(object sender, EventArgs e)
        {
            string reg = Regbox.Text;
            string brand = Brandbox.Text;
            string model = Modelbox.Text;
            string price = Pricebox.Text;

            if (string.IsNullOrWhiteSpace(reg))
            {
                MessageBox.Show("Registration number is required for editing.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "UPDATE Cars SET Brand = @Brand, Model = @Model, Price = @Price WHERE Reg = @Reg";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Reg", reg);
                        command.Parameters.AddWithValue("@Brand", brand);
                        command.Parameters.AddWithValue("@Model", model);
                        command.Parameters.AddWithValue("@Price", price);

                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Car details updated successfully!");
                    LoadData();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error: {ex.Message}");
                }
            }
        }

        private void Deletebtn_Click(object sender, EventArgs e)
        {
            string reg = Regbox.Text;

            if (string.IsNullOrWhiteSpace(reg))
            {
                MessageBox.Show("Registration number is required for deletion.");
                return;
            }

            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string query = "DELETE FROM Cars WHERE Reg = @Reg";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@Reg", reg);

                        command.ExecuteNonQuery();
                    }

                    MessageBox.Show("Car deleted successfully!");
                    LoadData();
                    ClearInputs();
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
