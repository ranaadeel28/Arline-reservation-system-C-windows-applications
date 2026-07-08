using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace ARSTry1
{
    public partial class FinalBillForm : Form
    {
        // Add these lines to fix the errors on Line 37
        private int _resId;
        private string _passengerName;
        private string _flightNum;
        private string _passport;
        private string _amount;

        // Use a constructor that accepts the ID
        public FinalBillForm(int resId, string name, string flight, string passport, string amount)
        {
            InitializeComponent();
            _resId = resId;
            _passengerName = name;
            _flightNum = flight;
            _passport = passport;
            _amount = amount;
        }
        private void FinalBillForm_Load(object sender, EventArgs e)
        {
            // Display the ID fetched from the previous save
            lblReservationID.Text = "RES-" + _resId.ToString("D5");

            // Load your dummy QR image into the PictureBox
            // picQRCode.Image = Properties.Resources.YourDummyQR;
        }
        private void btnPayNow_Click(object sender, EventArgs e)
        {
            string connString = @"Data Source=DESKTOP-OKU3347\SQLEXPRESS;Initial Catalog=ARS-Demo;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

            using (SqlConnection conn = new SqlConnection(connString))
            {
                conn.Open();
                // Start a transaction to ensure both steps succeed together
                SqlTransaction transaction = conn.BeginTransaction();

                try
                {
                    // 1. Logic to insert the reservation (standard INSERT query)
                    // ... your reservation insert code here ...

                    // 2. Logic to subtract 1 seat from the Flights table
                    string updateSeatsSql = @"UPDATE Flights 
                                     SET AvailableSeats = AvailableSeats - 1 
                                     WHERE FlightNumber = @fnum AND AvailableSeats > 0";

                    using (SqlCommand cmd = new SqlCommand(updateSeatsSql, conn, transaction))
                    {
                        cmd.Parameters.AddWithValue("@fnum", _flightNum);
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            // If the seat was successfully reduced, commit the changes
                            transaction.Commit();
                            MessageBox.Show("Seat reserved and seat count updated!");
                        }
                        else
                        {
                            // If no seats were available, cancel the reservation insert
                            transaction.Rollback();
                            MessageBox.Show("Sorry, no seats available for this flight.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Error during reservation: " + ex.Message);
                }
            }

            // Pass the details to the machine-generated ticket
            TicketForm officialTicket = new TicketForm(_resId, _passengerName, _flightNum, _passport, _amount);
            officialTicket.Show();
            this.Hide();
        }

       
    }
}
