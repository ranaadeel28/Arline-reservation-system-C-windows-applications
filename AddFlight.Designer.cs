namespace ARSTry1
{
    partial class AddFlight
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AddFlight));
            label1 = new Label();
            label2 = new Label();
            txtFlightNumber = new TextBox();
            label3 = new Label();
            txtDepAirport = new TextBox();
            txtArrAirport = new TextBox();
            btnAddNow = new Button();
            label4 = new Label();
            label6 = new Label();
            dtpDeparture = new DateTimePicker();
            label7 = new Label();
            cmbStatus = new ComboBox();
            dtpArrival = new DateTimePicker();
            label8 = new Label();
            label10 = new Label();
            txtPrice = new TextBox();
            txtSeats = new TextBox();
            label11 = new Label();
            BtnBack = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(128, 128, 255);
            label1.Location = new Point(1157, 98);
            label1.Name = "label1";
            label1.Size = new Size(356, 71);
            label1.TabIndex = 0;
            label1.Text = "ADD FLIGHT:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Gray;
            label2.Location = new Point(747, 375);
            label2.Name = "label2";
            label2.Size = new Size(277, 45);
            label2.TabIndex = 1;
            label2.Text = "FLIGHT NUMBER";
            // 
            // txtFlightNumber
            // 
            txtFlightNumber.Location = new Point(642, 433);
            txtFlightNumber.Name = "txtFlightNumber";
            txtFlightNumber.Size = new Size(493, 39);
            txtFlightNumber.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Gray;
            label3.Location = new Point(712, 578);
            label3.Name = "label3";
            label3.Size = new Size(348, 45);
            label3.TabIndex = 3;
            label3.Text = "DEPARTURE AIRPORT";
            // 
            // txtDepAirport
            // 
            txtDepAirport.Location = new Point(642, 636);
            txtDepAirport.Name = "txtDepAirport";
            txtDepAirport.Size = new Size(493, 39);
            txtDepAirport.TabIndex = 4;
            // 
            // txtArrAirport
            // 
            txtArrAirport.Location = new Point(642, 857);
            txtArrAirport.Name = "txtArrAirport";
            txtArrAirport.Size = new Size(493, 39);
            txtArrAirport.TabIndex = 5;
            // 
            // btnAddNow
            // 
            btnAddNow.BackColor = Color.FromArgb(128, 128, 255);
            btnAddNow.Font = new Font("Segoe UI", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddNow.ForeColor = SystemColors.ButtonHighlight;
            btnAddNow.Location = new Point(985, 1245);
            btnAddNow.Name = "btnAddNow";
            btnAddNow.Size = new Size(836, 117);
            btnAddNow.TabIndex = 6;
            btnAddNow.Text = "ADD NOW!";
            btnAddNow.UseVisualStyleBackColor = false;
            btnAddNow.Click += btnAddNow_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = Color.Gray;
            label4.Location = new Point(725, 800);
            label4.Name = "label4";
            label4.Size = new Size(299, 45);
            label4.TabIndex = 7;
            label4.Text = "ARRIVAL AIRPORT";
            label4.Click += label4_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.Gray;
            label6.Location = new Point(736, 991);
            label6.Name = "label6";
            label6.Size = new Size(288, 45);
            label6.TabIndex = 10;
            label6.Text = "DEPARTURE TIME";
            label6.Click += label6_Click;
            // 
            // dtpDeparture
            // 
            dtpDeparture.Location = new Point(677, 1053);
            dtpDeparture.Name = "dtpDeparture";
            dtpDeparture.Size = new Size(400, 39);
            dtpDeparture.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label7.ForeColor = Color.Gray;
            label7.Location = new Point(1880, 991);
            label7.Name = "label7";
            label7.Size = new Size(239, 45);
            label7.TabIndex = 12;
            label7.Text = "ARRIVAL TIME";
            // 
            // cmbStatus
            // 
            cmbStatus.FormattingEnabled = true;
            cmbStatus.Location = new Point(1768, 857);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(493, 40);
            cmbStatus.TabIndex = 13;
            // 
            // dtpArrival
            // 
            dtpArrival.Location = new Point(1787, 1053);
            dtpArrival.Name = "dtpArrival";
            dtpArrival.Size = new Size(400, 39);
            dtpArrival.TabIndex = 14;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.ForeColor = Color.Gray;
            label8.Location = new Point(1938, 800);
            label8.Name = "label8";
            label8.Size = new Size(136, 45);
            label8.TabIndex = 15;
            label8.Text = "STATUS";
            label8.Click += label8_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.ForeColor = Color.Gray;
            label10.Location = new Point(1938, 578);
            label10.Name = "label10";
            label10.Size = new Size(108, 45);
            label10.TabIndex = 18;
            label10.Text = "PRICE";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(1768, 636);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(493, 39);
            txtPrice.TabIndex = 19;
            // 
            // txtSeats
            // 
            txtSeats.Location = new Point(1768, 433);
            txtSeats.Name = "txtSeats";
            txtSeats.Size = new Size(493, 39);
            txtSeats.TabIndex = 20;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.ForeColor = Color.Gray;
            label11.Location = new Point(1877, 375);
            label11.Name = "label11";
            label11.Size = new Size(310, 45);
            label11.TabIndex = 21;
            label11.Text = "NUMBER OF SEATS";
            label11.Click += label11_Click;
            // 
            // BtnBack
            // 
            BtnBack.BackColor = SystemColors.ButtonFace;
            BtnBack.BackgroundImage = (Image)resources.GetObject("BtnBack.BackgroundImage");
            BtnBack.FlatStyle = FlatStyle.Flat;
            BtnBack.ForeColor = Color.FromArgb(128, 128, 255);
            BtnBack.Location = new Point(312, 106);
            BtnBack.Name = "BtnBack";
            BtnBack.Size = new Size(68, 63);
            BtnBack.TabIndex = 22;
            BtnBack.Text = ".";
            BtnBack.UseVisualStyleBackColor = false;
            BtnBack.Click += BtnBack_Click;
            // 
            // AddFlight
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2485, 1460);
            Controls.Add(BtnBack);
            Controls.Add(label11);
            Controls.Add(txtSeats);
            Controls.Add(txtPrice);
            Controls.Add(label10);
            Controls.Add(label8);
            Controls.Add(dtpArrival);
            Controls.Add(cmbStatus);
            Controls.Add(label7);
            Controls.Add(dtpDeparture);
            Controls.Add(label6);
            Controls.Add(label4);
            Controls.Add(btnAddNow);
            Controls.Add(txtArrAirport);
            Controls.Add(txtDepAirport);
            Controls.Add(label3);
            Controls.Add(txtFlightNumber);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AddFlight";
            Text = "AddFlight";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtFlightNumber;
        private Label label3;
        private TextBox txtDepAirport;
        private TextBox txtArrAirport;
        private Button btnAddNow;
        private Label label4;
        private Label label6;
        private DateTimePicker dtpDeparture;
        private Label label7;
        private ComboBox cmbStatus;
        private DateTimePicker dtpArrival;
        private Label label8;
        private Label label10;
        private TextBox txtPrice;
        private TextBox txtSeats;
        private Label label11;
        private Button BtnBack;
    }
}