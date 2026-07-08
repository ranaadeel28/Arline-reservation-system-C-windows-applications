using Microsoft.VisualBasic.Devices;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ARSTry1
{
    public partial class SBookingDetails : Form
    {
        public SBookingDetails(string flightName, string flightPrice, string flightRoute)
        {
            InitializeComponent();
            lblFlightNum.Text = flightName;
            lblDetailPrice.Text = flightPrice;
            lblDetailRoute.Text = flightRoute;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            BillGeneration bill = new BillGeneration();
            // Assuming '1' is the ID of the flight on this card
            bill.SelectedFlightID = 1;
            bill.ShowDialog();
        }
    }
}
