namespace ARSTry1
{
    partial class FlightStatus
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FlightStatus));
            label1 = new Label();
            label2 = new Label();
            txtFlightNumber = new TextBox();
            button1 = new Button();
            label3 = new Label();
            txtUpdatedStatus = new TextBox();
            button2 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(128, 128, 255);
            label1.Location = new Point(729, 119);
            label1.Name = "label1";
            label1.Size = new Size(556, 71);
            label1.TabIndex = 0;
            label1.Text = "Update Flight Status:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.AppWorkspace;
            label2.Location = new Point(853, 257);
            label2.Name = "label2";
            label2.Size = new Size(333, 59);
            label2.TabIndex = 1;
            label2.Text = "Flight Number:";
            // 
            // txtFlightNumber
            // 
            txtFlightNumber.Location = new Point(729, 338);
            txtFlightNumber.Name = "txtFlightNumber";
            txtFlightNumber.Size = new Size(556, 39);
            txtFlightNumber.TabIndex = 2;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 128, 255);
            button1.Font = new Font("Segoe UI", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(729, 644);
            button1.Name = "button1";
            button1.Size = new Size(556, 89);
            button1.TabIndex = 3;
            button1.Text = "UPDATE!";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.AppWorkspace;
            label3.Location = new Point(870, 443);
            label3.Name = "label3";
            label3.Size = new Size(298, 50);
            label3.TabIndex = 4;
            label3.Text = "Updated Status:";
            // 
            // txtUpdatedStatus
            // 
            txtUpdatedStatus.Location = new Point(729, 529);
            txtUpdatedStatus.Name = "txtUpdatedStatus";
            txtUpdatedStatus.Size = new Size(556, 39);
            txtUpdatedStatus.TabIndex = 5;
            // 
            // button2
            // 
            button2.BackgroundImage = (Image)resources.GetObject("button2.BackgroundImage");
            button2.ForeColor = Color.FromArgb(128, 128, 255);
            button2.Location = new Point(167, 100);
            button2.Name = "button2";
            button2.Size = new Size(65, 68);
            button2.TabIndex = 6;
            button2.Text = ".";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // FlightStatus
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ButtonFace;
            ClientSize = new Size(1864, 1067);
            Controls.Add(button2);
            Controls.Add(txtUpdatedStatus);
            Controls.Add(label3);
            Controls.Add(button1);
            Controls.Add(txtFlightNumber);
            Controls.Add(label2);
            Controls.Add(label1);
            ForeColor = Color.FromArgb(128, 128, 255);
            Name = "FlightStatus";
            Text = "FlightStatus";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtFlightNumber;
        private Button button1;
        private Label label3;
        private TextBox txtUpdatedStatus;
        private Button button2;
    }
}