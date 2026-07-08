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
    public partial class AddFlight : Form
    {
        string connectionString = @"Data Source=DESKTOP-OKU3347\SQLEXPRESS;Initial Catalog=ARS-Demo;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        public AddFlight()
        {
            InitializeComponent();

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void ClearFields()
        {
            txtFlightNumber.Clear();
            txtDepAirport.Clear();
            txtArrAirport.Clear();
            txtSeats.Clear();
            txtPrice.Clear();
            cmbStatus.SelectedIndex = -1;
        }
        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void btnAddNow_Click(object sender, EventArgs e)
        {
            // 2. Validation: Ensure important fields are not empty
            if (string.IsNullOrWhiteSpace(txtFlightNumber.Text) || string.IsNullOrWhiteSpace(txtPrice.Text))
            {
                MessageBox.Show("Please fill in the Flight Number and Price.");
                return;
            }

            // 3. Database Insert Logic
            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Query updated to use 'Price' instead of separate classes
                string sql = @"INSERT INTO Flights (FlightNumber, DepartureAirport, ArrivalAirport, DepartureTime, ArrivalTime, AvailableSeats, FlightStatus, Price) 
                       VALUES (@flightNum, @depAir, @arrAir, @depTime, @arrTime, @seats, @status, @price)";

                using (SqlCommand cmd = new SqlCommand(sql, conn))
                {
                    // Adding parameters from your form textboxes
                    cmd.Parameters.AddWithValue("@flightNum", txtFlightNumber.Text.Trim());
                    cmd.Parameters.AddWithValue("@depAir", txtDepAirport.Text.Trim());
                    cmd.Parameters.AddWithValue("@arrAir", txtArrAirport.Text.Trim());
                    cmd.Parameters.AddWithValue("@depTime", dtpDeparture.Value);
                    cmd.Parameters.AddWithValue("@arrTime", dtpArrival.Value);
                    cmd.Parameters.AddWithValue("@seats", txtSeats.Text.Trim());
                    cmd.Parameters.AddWithValue("@status", cmbStatus.SelectedItem?.ToString() ?? "On Time");
                    cmd.Parameters.AddWithValue("@price", txtPrice.Text.Trim()); // Combined Price field

                    try
                    {
                        conn.Open();
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("New Flight Added Successfully!");

                        // Optional: Clear fields after adding
                        ClearFields();
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Database Error: " + ex.Message);
                    }
                }
            }
        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void BtnBack_Click(object sender, EventArgs e)
        {
            menuAdmin AdminPortal = new menuAdmin();
            AdminPortal.Show();
            this.Hide();
        }
    }
}
