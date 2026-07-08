namespace ARSTry1
{
    partial class ViewReservation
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ViewReservation));
            label1 = new Label();
            label2 = new Label();
            txtFlightNumber = new TextBox();
            button1 = new Button();
            dgvReservations = new DataGridView();
            button2 = new Button();
            ((System.ComponentModel.ISupportInitialize)dgvReservations).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 19.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(128, 128, 255);
            label1.Location = new Point(1119, 69);
            label1.Name = "label1";
            label1.Size = new Size(574, 71);
            label1.TabIndex = 0;
            label1.Text = "VIEW RESERVATIONS:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.AppWorkspace;
            label2.Location = new Point(1221, 231);
            label2.Name = "label2";
            label2.Size = new Size(381, 59);
            label2.TabIndex = 1;
            label2.Text = "FLIGHT NUMBER:";
            // 
            // txtFlightNumber
            // 
            txtFlightNumber.Location = new Point(1119, 311);
            txtFlightNumber.Name = "txtFlightNumber";
            txtFlightNumber.Size = new Size(574, 39);
            txtFlightNumber.TabIndex = 2;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 128, 255);
            button1.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(1221, 400);
            button1.Name = "button1";
            button1.Size = new Size(381, 75);
            button1.TabIndex = 3;
            button1.Text = "View!";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // dgvReservations
            // 
            dgvReservations.BackgroundColor = SystemColors.AppWorkspace;
            dgvReservations.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReservations.Location = new Point(151, 548);
            dgvReservations.Name = "dgvReservations";
            dgvReservations.RowHeadersWidth = 82;
            dgvReservations.Size = new Size(2273, 833);
            dgvReservations.TabIndex = 0;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.AppWorkspace;
            button2.BackgroundImage = (Image)resources.GetObject("button2.BackgroundImage");
            button2.ForeColor = Color.FromArgb(128, 128, 255);
            button2.Location = new Point(390, 69);
            button2.Name = "button2";
            button2.Size = new Size(63, 65);
            button2.TabIndex = 4;
            button2.Text = ".";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // ViewReservation
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2564, 1457);
            Controls.Add(button2);
            Controls.Add(dgvReservations);
            Controls.Add(button1);
            Controls.Add(txtFlightNumber);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "ViewReservation";
            Text = "ViewReservation";
            ((System.ComponentModel.ISupportInitialize)dgvReservations).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtFlightNumber;
        private Button button1;
        private DataGridView dgvReservations;
        private Button button2;
    }
}