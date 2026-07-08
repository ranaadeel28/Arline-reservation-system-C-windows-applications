namespace ARSTry1
{
    partial class FinalBillForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FinalBillForm));
            label1 = new Label();
            label2 = new Label();
            panel1 = new Panel();
            lblReservationID = new Label();
            label3 = new Label();
            pictureBox1 = new PictureBox();
            btnPayNow = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(128, 128, 255);
            label1.Location = new Point(954, 90);
            label1.Name = "label1";
            label1.Size = new Size(645, 71);
            label1.TabIndex = 0;
            label1.Text = "Machine Generated Bill !";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.DimGray;
            label2.Location = new Point(1130, 248);
            label2.Name = "label2";
            label2.Size = new Size(332, 59);
            label2.TabIndex = 1;
            label2.Text = "Reservation ID:";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.AppWorkspace;
            panel1.Controls.Add(lblReservationID);
            panel1.Location = new Point(954, 323);
            panel1.Name = "panel1";
            panel1.Size = new Size(645, 71);
            panel1.TabIndex = 2;
            // 
            // lblReservationID
            // 
            lblReservationID.AutoSize = true;
            lblReservationID.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblReservationID.Location = new Point(225, 15);
            lblReservationID.Name = "lblReservationID";
            lblReservationID.Size = new Size(223, 40);
            lblReservationID.TabIndex = 3;
            lblReservationID.Text = "lblReservationID";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.ControlDarkDark;
            label3.Location = new Point(1130, 601);
            label3.Name = "label3";
            label3.Size = new Size(354, 65);
            label3.TabIndex = 3;
            label3.Text = "Scan QR Code:";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(886, 710);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(832, 593);
            pictureBox1.TabIndex = 4;
            pictureBox1.TabStop = false;
            // 
            // btnPayNow
            // 
            btnPayNow.BackColor = Color.FromArgb(128, 128, 255);
            btnPayNow.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPayNow.ForeColor = SystemColors.ButtonHighlight;
            btnPayNow.Location = new Point(994, 1377);
            btnPayNow.Name = "btnPayNow";
            btnPayNow.Size = new Size(645, 91);
            btnPayNow.TabIndex = 5;
            btnPayNow.Text = "PAY NOW!";
            btnPayNow.UseVisualStyleBackColor = false;
            btnPayNow.Click += btnPayNow_Click;
            // 
            // FinalBillForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2490, 1559);
            Controls.Add(btnPayNow);
            Controls.Add(pictureBox1);
            Controls.Add(label3);
            Controls.Add(panel1);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FinalBillForm";
            Text = "FinalBillForm";
            Load += FinalBillForm_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Panel panel1;
        private Label lblReservationID;
        private Label label3;
        private PictureBox pictureBox1;
        private Button btnPayNow;
    }
}