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
    public partial class DriverDashBoard : Form
    {
        public DriverDashBoard()
        {
            InitializeComponent();
        }

        private void Assignbtn_Click(object sender, EventArgs e)
        {
            AssignedTrips assignedTrips = new AssignedTrips();
            assignedTrips.Show();
            this.Hide();
        }

        private void Detailsbtn_Click(object sender, EventArgs e)
        {
            DriverDetailsManage driverDetailsManage = new DriverDetailsManage();
            driverDetailsManage.Show();
            this.Hide();
        }
    }
}
