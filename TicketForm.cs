using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace ARSTry1
{
    public partial class TicketForm : Form
    {
        public TicketForm(int resID, string name, string flight, string passport, string amount)
        {
            InitializeComponent();
            // Machine-generated formatting
            lblTicketResID.Text = "ID: " + resID.ToString("D6"); // Formats as 000001
            lblTicketName.Text = name.ToUpper();
            lblTicketFlight.Text = flight;
            lblTicketPassport.Text = "PPT: " + passport;
            lblTicketAmount.Text = "PAID: PKR " + amount;

            // Set current date as Issue Date
            lblIssueDate.Text = DateTime.Now.ToString("dd MMM yyyy");
        }

        private void TicketForm_Load(object sender, EventArgs e)
        {

        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            // Open the preview window so user can choose "Save as PDF" or Print
            printPreviewDialog1.ShowDialog();
        }

        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            // 1.Capture the ticket form as a bitmap(image)
            Bitmap ticketGraphics = new Bitmap(this.Width, this.Height);
            this.DrawToBitmap(ticketGraphics, new Rectangle(0, 0, this.Width, this.Height));

            // 2. Draw that image onto the printer's page
            e.Graphics.DrawImage(ticketGraphics, 0, 0);
        }
    }
}
