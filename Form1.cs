using System;
using System.Windows.Forms;
using ARSTry1.NewFolder;
using System.Data;
using Microsoft.Data.SqlClient;

namespace ARSTry1
{
    public partial class Signup_Form : Form
    {
        string connectionString = @"Data Source=DESKTOP-OKU3347\SQLEXPRESS;Initial Catalog=ARS-Demo;Integrated Security=True;Encrypt=True;TrustServerCertificate=True";


        private SqlConnection con;
        public Signup_Form()
        {
            InitializeComponent();
            con = new SqlConnection(connectionString);
        }


        private void Signup_Form_Load(object sender, EventArgs e)
        {

        }

        private void Login_link_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Login_Form loginForm = new Login_Form();
            loginForm.Show();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string fullName = textBox1.Text;
            string email = textBox2.Text;
            string password = textBox3.Text;
            string passportNumText = textBox4.Text;

            if (!int.TryParse(passportNumText, out int passportNum))
            {
                MessageBox.Show("Passport Number must be a valid number.");
                return;
            }

            string query = "INSERT INTO Signup_form (Email, Full_Name, Password, Passport_Num) VALUES (@Email, @FullName, @Password, @PassportNum)";

            try
            {
                using (SqlCommand cmd = new SqlCommand(query, con))
                {
                    cmd.Parameters.Add("@Email", SqlDbType.VarChar, 500).Value = email;
                    cmd.Parameters.Add("@FullName", SqlDbType.VarChar, 100).Value = fullName;
                    cmd.Parameters.Add("@Password", SqlDbType.VarChar, 30).Value = password;
                    cmd.Parameters.Add("@PassportNum", SqlDbType.Int).Value = passportNum;

                    con.Open();
                    int result = cmd.ExecuteNonQuery();
                    con.Close();

                    if (result > 0)
                    {
                        MessageBox.Show("Account created successfully!");
                        Login_Form login = new Login_Form();
                        login.Show();
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("Signup failed. Please try again.");
                    }
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627) // Duplicate email
                {
                    MessageBox.Show("This email is already registered.");
                }
                else
                {
                    MessageBox.Show("Database error: " + ex.Message);
                }
            }

        }
    }
}

