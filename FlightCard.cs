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
    public partial class FlightCard : UserControl
    {
        public FlightCard()
        {
            InitializeComponent();
        }

        private void BookBtn_Click(object sender, EventArgs e)
        {
            // 1. Create the form instance
            BillGeneration bookingForm = new BillGeneration();

            // 2. Pass the ID of the flight (this is the key for your SQL query)
            // Assuming '1' is the ID for this specific flight card
            bookingForm.SelectedFlightID = 1;

            // 3. Show the form
            bookingForm.ShowDialog(); ;
            this.Hide();
        }

        private void lblRoute_Click(object sender, EventArgs e)
        {

        }
    }
}
