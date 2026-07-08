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
    public static class GlobalUser
    {
        public static string UserEmail { get; set; }
    }

    public partial class BillGeneration : Form
    {
        string connectionString = @"Data Source=DESKTOP-OKU3347\SQLEXPRESS;Initial Catalog=ARS-Demo;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";

        // This variable hides the price from the UI but keeps it for the DB
        private string hiddenPrice = "0";

        public int SelectedFlightID { get; set; }

        public BillGeneration()
        {
            InitializeComponent();
        }

        private void BillGeneration_Load(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(GlobalUser.UserEmail))
            {
                MessageBox.Show("User session expired. Please log in again.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                try
                {
                    conn.Open();

                    // 1. Fetch User Data
                    string userSql = "SELECT Full_Name, Email, Passport_Num FROM Signup_form WHERE Email = @uEmail";
                    SqlCommand userCmd = new SqlCommand(userSql, conn);
                    userCmd.Parameters.AddWithValue("@uEmail", GlobalUser.UserEmail);

                    SqlDataReader userReader = userCmd.ExecuteReader();
                    if (userReader.Read())
                    {
                        label5.Text = userReader["Full_Name"].ToString();
                        label7.Text = userReader["Email"].ToString();
                        label10.Text = userReader["Passport_Num"].ToString();
                    }
                    userReader.Close();

                    // 2. Fetch Flight Data AND Price
                    string flightSql = "SELECT FlightNumber, Price FROM Flights WHERE FlightID = @fID";
                    SqlCommand flightCmd = new SqlCommand(flightSql, conn);
                    flightCmd.Parameters.AddWithValue("@fID", this.SelectedFlightID);

                    SqlDataReader flightReader = flightCmd.ExecuteReader();
                    if (flightReader.Read())
                    {
                        lblFlightNumDisplay.Text = flightReader["FlightNumber"].ToString();
                        // Store price in variable, NOT a label
                        hiddenPrice = flightReader["Price"].ToString();
                    }
                    flightReader.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtContactNum.Text))
            {
                MessageBox.Show("Please enter a Contact Number.");
                return;
            }

            using (SqlConnection conn = new SqlConnection(connectionString))
            {
                // Updated SQL to include Price
                string sql = @"INSERT INTO dbo.Reservations (FullName, Email, ContactNumber, PassportNumber, FlightNumber, Price) 
                               VALUES (@name, @email, @contact, @passport, @flight, @price);
                               SELECT SCOPE_IDENTITY();";

                SqlCommand cmd = new SqlCommand(sql, conn);

                cmd.Parameters.AddWithValue("@name", label5.Text);
                cmd.Parameters.AddWithValue("@email", label7.Text);
                cmd.Parameters.AddWithValue("@contact", txtContactNum.Text);
                cmd.Parameters.AddWithValue("@passport", label10.Text);
                cmd.Parameters.AddWithValue("@flight", lblFlightNumDisplay.Text);

                // FIX: Use hiddenPrice variable instead of lblPriceDisplay
                cmd.Parameters.AddWithValue("@price", hiddenPrice);

                try
                {
                    conn.Open();
                    object result = cmd.ExecuteScalar();
                    int reservationId = (result != null) ? Convert.ToInt32(result) : 0;

                    MessageBox.Show("Reservation successfully saved!");

                    // This opens your phone-style UI
                    // We pass ID, Name, Flight, Passport, and the Hidden Price
                    FinalBillForm billPreview = new FinalBillForm(reservationId, label5.Text, lblFlightNumDisplay.Text, label10.Text, hiddenPrice);

                    billPreview.Show();
                    this.Hide();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Database Error: " + ex.Message);
                }
            }
        }
    }
}