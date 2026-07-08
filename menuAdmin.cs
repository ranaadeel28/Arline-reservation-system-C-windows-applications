using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ARSTry1
{
    public partial class menuAdmin : Form
    {
        public menuAdmin()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FlightStatus StatusFlight = new FlightStatus();
            StatusFlight.Show();
            this.Hide();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnRES_Click(object sender, EventArgs e)
        {
            ViewReservation ReservationView = new ViewReservation();
            ReservationView.Show();
            this.Hide();
        }

        private void btnAddFlight_Click(object sender, EventArgs e)
        {
            AddFlight FlightPortal = new AddFlight();
            FlightPortal.Show();
            this.Hide();
        }
    }
}
