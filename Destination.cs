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
    public partial class Destination : Form
    {
        string connectionString = @"Data Source=DESKTOP-OKU3347\SQLEXPRESS;Initial Catalog=ARS-Demo;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        public Destination()
        {
            InitializeComponent();

        }

        private void button1_Click(object sender, EventArgs e)
        {
            // Clear old cards from the FlowLayoutPanel
            flowLayoutPanel.Controls.Clear();

            using (SqlConnection con = new SqlConnection(connectionString))
            {
                // Query to find all flights 
                string query = @"SELECT * FROM Flights 
                         WHERE DepartureAirport = @From AND ArrivalAirport = @To 
                         AND DepartureTime BETWEEN '2026-01-01' AND '2026-01-31' 
                         ORDER BY DepartureTime ASC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@From", comboBox1.Text);
                cmd.Parameters.AddWithValue("@To", comboBox2.Text);

                con.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    FlightCard card = new FlightCard();

                    // Use the exact names you set in the Properties window
                    card.lblFlightNum.Text = reader["FlightNumber"].ToString();
                    card.lblPrice.Text = "PKR " + reader["Price"].ToString();

                    DateTime depTime = Convert.ToDateTime(reader["DepartureTime"]);
                    card.lblDate.Text = depTime.ToString("dddd, MMM dd, yyyy");
                    card.lblTime.Text = depTime.ToString("hh:mm tt");
                    string departureCity = reader["DepartureAirport"].ToString().Split(',').Last().Trim();
                    string arrivalCity = reader["ArrivalAirport"].ToString().Split(',').Last().Trim();

                    card.lblRoute.Text = departureCity + " to " + arrivalCity;

                    flowLayoutPanel.Controls.Add(card);
                }
            }
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
