namespace ARSTry1
{
    partial class FlightCard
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FlightCard));
            pictureBox1 = new PictureBox();
            lblFlightNum = new Label();
            lblRoute = new Label();
            lblDate = new Label();
            label1 = new Label();
            lblPrice = new Label();
            lblTime = new Label();
            BookBtn = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(17, 18);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(154, 152);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lblFlightNum
            // 
            lblFlightNum.AutoSize = true;
            lblFlightNum.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblFlightNum.ForeColor = Color.FromArgb(128, 128, 255);
            lblFlightNum.Location = new Point(374, 18);
            lblFlightNum.Name = "lblFlightNum";
            lblFlightNum.Size = new Size(110, 45);
            lblFlightNum.TabIndex = 1;
            lblFlightNum.Text = "label1";
            // 
            // lblRoute
            // 
            lblRoute.AutoSize = true;
            lblRoute.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblRoute.ForeColor = SystemColors.ActiveCaptionText;
            lblRoute.Location = new Point(200, 59);
            lblRoute.Name = "lblRoute";
            lblRoute.Size = new Size(83, 32);
            lblRoute.TabIndex = 2;
            lblRoute.Text = "label2";
            lblRoute.Click += lblRoute_Click;
            // 
            // lblDate
            // 
            lblDate.AutoSize = true;
            lblDate.Location = new Point(200, 102);
            lblDate.Name = "lblDate";
            lblDate.Size = new Size(78, 32);
            lblDate.TabIndex = 3;
            lblDate.Text = "label1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10.875F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.Goldenrod;
            label1.Location = new Point(555, 139);
            label1.Name = "label1";
            label1.Size = new Size(137, 40);
            label1.TabIndex = 4;
            label1.Text = "★★★★★";
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(200, 145);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(78, 32);
            lblPrice.TabIndex = 5;
            lblPrice.Text = "label2";
            // 
            // lblTime
            // 
            lblTime.AutoSize = true;
            lblTime.Location = new Point(555, 102);
            lblTime.Name = "lblTime";
            lblTime.Size = new Size(78, 32);
            lblTime.TabIndex = 6;
            lblTime.Text = "label2";
            // 
            // BookBtn
            // 
            BookBtn.BackColor = Color.FromArgb(128, 128, 255);
            BookBtn.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            BookBtn.ForeColor = SystemColors.ButtonHighlight;
            BookBtn.Location = new Point(258, 220);
            BookBtn.Name = "BookBtn";
            BookBtn.Size = new Size(226, 46);
            BookBtn.TabIndex = 7;
            BookBtn.Text = "BOOK NOW!";
            BookBtn.UseVisualStyleBackColor = false;
            BookBtn.Click += BookBtn_Click;
            // 
            // FlightCard
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            Controls.Add(BookBtn);
            Controls.Add(lblTime);
            Controls.Add(lblPrice);
            Controls.Add(label1);
            Controls.Add(lblDate);
            Controls.Add(lblRoute);
            Controls.Add(lblFlightNum);
            Controls.Add(pictureBox1);
            Name = "FlightCard";
            Size = new Size(821, 286);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        public Label lblFlightNum;
        public Label lblRoute;
        public Label lblDate;
        public Label lblPrice;
        public Label lblTime;
        private Button BookBtn;
    }
}
