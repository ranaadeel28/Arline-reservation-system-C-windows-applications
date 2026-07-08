namespace ARSTry1
{
    partial class SBookingDetails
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SBookingDetails));
            pictureBox1 = new PictureBox();
            lblFlightNum = new Label();
            lblDetailRoute = new Label();
            lblDetailPrice = new Label();
            button1 = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(836, 159);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(500, 476);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lblFlightNum
            // 
            lblFlightNum.AutoSize = true;
            lblFlightNum.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFlightNum.ForeColor = Color.FromArgb(128, 128, 255);
            lblFlightNum.Location = new Point(1015, 692);
            lblFlightNum.Name = "lblFlightNum";
            lblFlightNum.Size = new Size(110, 45);
            lblFlightNum.TabIndex = 1;
            lblFlightNum.Text = "label1";
            // 
            // lblDetailRoute
            // 
            lblDetailRoute.AutoSize = true;
            lblDetailRoute.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailRoute.Location = new Point(858, 790);
            lblDetailRoute.Name = "lblDetailRoute";
            lblDetailRoute.Size = new Size(110, 45);
            lblDetailRoute.TabIndex = 2;
            lblDetailRoute.Text = "label2";
            // 
            // lblDetailPrice
            // 
            lblDetailPrice.AutoSize = true;
            lblDetailPrice.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblDetailPrice.Location = new Point(1015, 867);
            lblDetailPrice.Name = "lblDetailPrice";
            lblDetailPrice.Size = new Size(110, 45);
            lblDetailPrice.TabIndex = 3;
            lblDetailPrice.Text = "label3";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 128, 255);
            button1.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(836, 1048);
            button1.Name = "button1";
            button1.Size = new Size(500, 46);
            button1.TabIndex = 4;
            button1.Text = "Confirm Booking";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.DarkGoldenrod;
            label1.Location = new Point(972, 939);
            label1.Name = "label1";
            label1.Size = new Size(182, 50);
            label1.TabIndex = 5;
            label1.Text = "⭐⭐⭐⭐⭐";
            // 
            // SBookingDetails
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImageLayout = ImageLayout.None;
            ClientSize = new Size(1859, 1256);
            Controls.Add(label1);
            Controls.Add(button1);
            Controls.Add(lblDetailPrice);
            Controls.Add(lblDetailRoute);
            Controls.Add(lblFlightNum);
            Controls.Add(pictureBox1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "SBookingDetails";
            Text = "BOOK NOW!";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label lblFlightNum;
        private Label lblDetailRoute;
        private Label lblDetailPrice;
        private Button button1;
        private Label label1;
    }
}