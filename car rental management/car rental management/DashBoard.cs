using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace car_rental_management
{
    public partial class DashBoard : Form
    {
        public DashBoard()
        {
            InitializeComponent();
        }

        private void Bookbtn_Click(object sender, EventArgs e)
        {
            BookCar bookCar = new BookCar();
            bookCar.Show();
            this.Hide();
        }

        private void Managebtn_Click(object sender, EventArgs e)
        {
            ManageCar manageCar = new ManageCar();
            manageCar.Show();
            this.Hide();
        }

        private void Detailsbtn_Click(object sender, EventArgs e)
        {
            Details details = new Details();
            details.Show();
            this.Hide();
        }

        

        private void Driversbtn_Click(object sender, EventArgs e)
        {
            DriverDetails driverdetails = new DriverDetails();  
            driverdetails.Show();
            this.Hide();
        }

        

        private void Feedbackbtn_Click(object sender, EventArgs e)
        {
            FeedbackPage feedbackPage = new FeedbackPage(); 
            feedbackPage.Show();
            this.Hide();
        }

        private void Logoutbtn_Click(object sender, EventArgs e)
        {
            Login login = new Login();
            login.Show();
            this.Hide();
        }
    }
}
