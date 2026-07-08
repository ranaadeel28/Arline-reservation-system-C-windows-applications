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
    public partial class FlightStatus : Form
    {
        public FlightStatus()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-OKU3347\SQLEXPRESS;Initial Catalog=ARS-Demo;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

            // 1. Validate inputs
            if (string.IsNullOrWhiteSpace(txtFlightNumber.Text) || string.IsNullOrWhiteSpace(txtUpdatedStatus.Text))
            {
                MessageBox.Show("Please provide both Flight Number and the New Status.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();
                    // 2. SQL Update Statement
                    // We use SET to change the FlightStatus column
                    string sql = "UPDATE Flights SET FlightStatus = @status WHERE FlightNumber = @fnum";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@status", txtUpdatedStatus.Text.Trim());
                        cmd.Parameters.AddWithValue("@fnum", txtFlightNumber.Text.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Flight Status Updated Successfully!");
                        }
                        else
                        {
                            MessageBox.Show("No flight found with that Flight Number.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            menuAdmin AdminPortal = new menuAdmin();
            AdminPortal.Show();
            this.Hide();
        }
    }
}
