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
    public partial class ViewReservation : Form
    {
        public ViewReservation()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = @"Data Source=DESKTOP-OKU3347\SQLEXPRESS;Initial Catalog=ARS-Demo;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

            // 1. Define the query
            // If FlightNumber is empty, show all. Otherwise, filter by the entered number.
            string flightNum = txtFlightNumber.Text.Trim();
            string sql = "SELECT * FROM Reservations";

            if (!string.IsNullOrEmpty(flightNum))
            {
                sql += " WHERE FlightNumber = @fnum";
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        if (!string.IsNullOrEmpty(flightNum))
                        {
                            cmd.Parameters.AddWithValue("@fnum", flightNum);
                        }

                        // 2. Use a DataAdapter to fill a DataTable
                        SqlDataAdapter da = new SqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        // 3. Bind the DataTable to your DataGridView
                        dgvReservations.DataSource = dt;

                        if (dt.Rows.Count == 0)
                        {
                            MessageBox.Show("No reservations found for this flight.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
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
