namespace ARSTry1
{
    partial class TicketForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(TicketForm));
            btnPrint = new Button();
            label1 = new Label();
            panel1 = new Panel();
            lblIssueDate = new Label();
            lblTicketAmount = new Label();
            lblTicketResID = new Label();
            lblTicketPassport = new Label();
            lblTicketName = new Label();
            lblTicketFlight = new Label();
            pictureBox1 = new PictureBox();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printPreviewDialog1 = new PrintPreviewDialog();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // btnPrint
            // 
            btnPrint.BackColor = Color.FromArgb(128, 128, 255);
            btnPrint.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPrint.ForeColor = SystemColors.ButtonHighlight;
            btnPrint.Location = new Point(698, 737);
            btnPrint.Name = "btnPrint";
            btnPrint.Size = new Size(258, 66);
            btnPrint.TabIndex = 0;
            btnPrint.Text = "Print Tricket";
            btnPrint.UseVisualStyleBackColor = false;
            btnPrint.Click += btnPrint_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(128, 128, 255);
            label1.Location = new Point(741, 25);
            label1.Name = "label1";
            label1.Size = new Size(243, 71);
            label1.TabIndex = 1;
            label1.Text = "E-Ticket:";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.AppWorkspace;
            panel1.Controls.Add(lblIssueDate);
            panel1.Controls.Add(lblTicketAmount);
            panel1.Controls.Add(lblTicketResID);
            panel1.Controls.Add(lblTicketPassport);
            panel1.Controls.Add(lblTicketName);
            panel1.Controls.Add(lblTicketFlight);
            panel1.Controls.Add(pictureBox1);
            panel1.Location = new Point(84, 129);
            panel1.Name = "panel1";
            panel1.Size = new Size(1523, 550);
            panel1.TabIndex = 2;
            // 
            // lblIssueDate
            // 
            lblIssueDate.AutoSize = true;
            lblIssueDate.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblIssueDate.ForeColor = SystemColors.ButtonHighlight;
            lblIssueDate.Location = new Point(1195, 215);
            lblIssueDate.Name = "lblIssueDate";
            lblIssueDate.Size = new Size(202, 45);
            lblIssueDate.TabIndex = 3;
            lblIssueDate.Text = "lblIssueDate";
            // 
            // lblTicketAmount
            // 
            lblTicketAmount.AutoSize = true;
            lblTicketAmount.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTicketAmount.ForeColor = SystemColors.ButtonHighlight;
            lblTicketAmount.Location = new Point(614, 385);
            lblTicketAmount.Name = "lblTicketAmount";
            lblTicketAmount.Size = new Size(279, 45);
            lblTicketAmount.TabIndex = 5;
            lblTicketAmount.Text = " lblTicketAmount";
            // 
            // lblTicketResID
            // 
            lblTicketResID.AutoSize = true;
            lblTicketResID.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTicketResID.ForeColor = SystemColors.ButtonHighlight;
            lblTicketResID.Location = new Point(328, 266);
            lblTicketResID.Name = "lblTicketResID";
            lblTicketResID.Size = new Size(233, 45);
            lblTicketResID.TabIndex = 3;
            lblTicketResID.Text = "lblTicketResID";
            // 
            // lblTicketPassport
            // 
            lblTicketPassport.AutoSize = true;
            lblTicketPassport.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTicketPassport.ForeColor = SystemColors.ButtonHighlight;
            lblTicketPassport.Location = new Point(328, 191);
            lblTicketPassport.Name = "lblTicketPassport";
            lblTicketPassport.Size = new Size(278, 45);
            lblTicketPassport.TabIndex = 4;
            lblTicketPassport.Text = "lblTicketPassport";
            // 
            // lblTicketName
            // 
            lblTicketName.AutoSize = true;
            lblTicketName.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTicketName.ForeColor = SystemColors.ButtonHighlight;
            lblTicketName.Location = new Point(328, 121);
            lblTicketName.Name = "lblTicketName";
            lblTicketName.Size = new Size(236, 45);
            lblTicketName.TabIndex = 3;
            lblTicketName.Text = "lblTicketName";
            // 
            // lblTicketFlight
            // 
            lblTicketFlight.AutoSize = true;
            lblTicketFlight.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblTicketFlight.ForeColor = Color.FromArgb(128, 128, 255);
            lblTicketFlight.Location = new Point(657, 35);
            lblTicketFlight.Name = "lblTicketFlight";
            lblTicketFlight.Size = new Size(353, 65);
            lblTicketFlight.TabIndex = 3;
            lblTicketFlight.Text = "lblTicketFlight";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(35, 35);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(151, 156);
            pictureBox1.TabIndex = 3;
            pictureBox1.TabStop = false;
            // 
            // printDocument1
            // 
            printDocument1.PrintPage += printDocument1_PrintPage;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // TicketForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2187, 1179);
            Controls.Add(panel1);
            Controls.Add(label1);
            Controls.Add(btnPrint);
            Name = "TicketForm";
            Text = "TicketForm";
            Load += TicketForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnPrint;
        private Label label1;
        private Panel panel1;
        private Label lblTicketName;
        private Label lblTicketFlight;
        private PictureBox pictureBox1;
        private Label lblTicketPassport;
        private Label lblTicketResID;
        private Label lblTicketAmount;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintPreviewDialog printPreviewDialog1;
        private Label lblIssueDate;
    }
}