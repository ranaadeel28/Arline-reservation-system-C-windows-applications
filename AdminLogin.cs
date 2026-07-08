using ARSTry1;
using Microsoft.Data.SqlClient;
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
    public partial class AdminLogin : Form
    {
        string connectionString = @"Data Source=DESKTOP-OKU3347\SQLEXPRESS;Initial Catalog=ARS-Demo;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";
        public AdminLogin()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {
         
        }

        private void btnAdminLogin_Click(object sender, EventArgs e)
        {
            // 1. Check if input fields are empty
            if (string.IsNullOrWhiteSpace(txtAdminID.Text) || string.IsNullOrWhiteSpace(txtPassword.Text))
            {
                MessageBox.Show("Please enter both Admin ID and Password.");
                return;
            }

            try
            {
                using (SqlConnection conn = new SqlConnection(connectionString))
                {
                    conn.Open();

                    // 2. Query matches your Admin_Table structure
                    string sql = "SELECT COUNT(*) FROM Admin_Table WHERE AdminID = @id AND AdminPassword = @pass";

                    using (SqlCommand cmd = new SqlCommand(sql, conn))
                    {
                        // Use Trim() to remove accidental spaces
                        cmd.Parameters.AddWithValue("@id", txtAdminID.Text.Trim());
                        cmd.Parameters.AddWithValue("@pass", txtPassword.Text.Trim());

                        int count = (int)cmd.ExecuteScalar();

                        // 3. Logic for successful login
                        if (count > 0)
                        {
                            MessageBox.Show("Login Successful! Welcome Admin.");

                            // Navigation to your newly created Admin Menu
                            menuAdmin menuPortal = new menuAdmin();
                            menuPortal.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Invalid Admin ID or Password.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Database Error: " + ex.Message);
            }
        }
    }
}
