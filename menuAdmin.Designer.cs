namespace ARSTry1
{
    partial class menuAdmin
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
            btnAddFlight = new Button();
            btnUPS = new Button();
            label1 = new Label();
            label2 = new Label();
            btnRES = new Button();
            label3 = new Label();
            SuspendLayout();
            // 
            // btnAddFlight
            // 
            btnAddFlight.BackColor = Color.White;
            btnAddFlight.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAddFlight.ForeColor = Color.Fuchsia;
            btnAddFlight.Location = new Point(342, 224);
            btnAddFlight.Name = "btnAddFlight";
            btnAddFlight.Size = new Size(422, 46);
            btnAddFlight.TabIndex = 0;
            btnAddFlight.Text = "Click here!";
            btnAddFlight.UseVisualStyleBackColor = false;
            btnAddFlight.Click += btnAddFlight_Click;
            // 
            // btnUPS
            // 
            btnUPS.BackColor = SystemColors.ButtonHighlight;
            btnUPS.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnUPS.ForeColor = Color.Fuchsia;
            btnUPS.Location = new Point(342, 401);
            btnUPS.Name = "btnUPS";
            btnUPS.Size = new Size(422, 46);
            btnUPS.TabIndex = 1;
            btnUPS.Text = "Click Here!";
            btnUPS.UseVisualStyleBackColor = false;
            btnUPS.Click += button2_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(128, 128, 255);
            label1.Location = new Point(417, 159);
            label1.Name = "label1";
            label1.Size = new Size(269, 50);
            label1.TabIndex = 2;
            label1.Text = "ADD FLIGHTS:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(128, 128, 255);
            label2.Location = new Point(352, 334);
            label2.Name = "label2";
            label2.Size = new Size(397, 45);
            label2.TabIndex = 3;
            label2.Text = "UPDATE FLIGHT STATUS:";
            label2.Click += label2_Click;
            // 
            // btnRES
            // 
            btnRES.BackColor = SystemColors.ButtonHighlight;
            btnRES.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnRES.ForeColor = Color.Fuchsia;
            btnRES.Location = new Point(342, 562);
            btnRES.Name = "btnRES";
            btnRES.Size = new Size(422, 46);
            btnRES.TabIndex = 4;
            btnRES.Text = "Click Here!";
            btnRES.UseVisualStyleBackColor = false;
            btnRES.Click += btnRES_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.FromArgb(128, 128, 255);
            label3.Location = new Point(379, 491);
            label3.Name = "label3";
            label3.Size = new Size(349, 45);
            label3.TabIndex = 5;
            label3.Text = "VIEW RESERVATIONS:";
            // 
            // menuAdmin
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1171, 764);
            Controls.Add(label3);
            Controls.Add(btnRES);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(btnUPS);
            Controls.Add(btnAddFlight);
            Name = "menuAdmin";
            Text = "menuAdmin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAddFlight;
        private Button btnUPS;
        private Label label1;
        private Label label2;
        private Button btnRES;
        private Label label3;
    }
}