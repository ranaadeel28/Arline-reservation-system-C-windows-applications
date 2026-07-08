namespace ARSTry1
{
    partial class Destination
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Destination));
            pictureBox1 = new PictureBox();
            label1 = new Label();
            label2 = new Label();
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            button1 = new Button();
            flowLayoutPanel = new FlowLayoutPanel();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // pictureBox1
            // 
            pictureBox1.Image = (Image)resources.GetObject("pictureBox1.Image");
            pictureBox1.Location = new Point(947, 30);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(480, 477);
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(128, 128, 255);
            label1.Location = new Point(1008, 538);
            label1.Name = "label1";
            label1.Size = new Size(363, 59);
            label1.TabIndex = 1;
            label1.Text = "Select Departure";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.FromArgb(128, 128, 255);
            label2.Location = new Point(991, 736);
            label2.Name = "label2";
            label2.Size = new Size(390, 59);
            label2.TabIndex = 2;
            label2.Text = "Select Destination";
            // 
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Items.AddRange(new object[] { "Jinnah International Airport, Karachi", "Allama Iqbal International Airport, Lahore", "Islamabad International Airport, Islamabad", "Bacha Khan International Airport, Peshawar", "Multan International Airport, Multan", "Sialkot International Airport, Sialkot", "Faisalabad International Airport, Faisalabad", "Quetta International Airport, Quetta", "Skardu International Airport, Skardu", "Gilgit Airport, Gilgit", "New Gwadar International Airport, Gawadar", "Dubai International Airport, Dubai", "Heathrow Airport,London", "Hartsfield-Jackson Atlanta, Atlanta", "Haneda Airport, Tokyo", "Istanbul Airport, Istanbul", "Changi Airport, Singapore\t", "Hamad International Airport, Doha", "Charles de Gaulle Airport, Paris", "John F. Kennedy International,New York", "Incheon International Airport, Seoul" });
            comboBox1.Location = new Point(947, 614);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(480, 40);
            comboBox1.TabIndex = 3;
            comboBox1.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "Jinnah International Airport, Karachi", "Allama Iqbal International Airport, Lahore", "Islamabad International Airport, Islamabad", "Bacha Khan International Airport, Peshawar", "Multan International Airport, Multan", "Sialkot International Airport, Sialkot", "Faisalabad International Airport, Faisalabad", "Quetta International Airport, Quetta", "Skardu International Airport, Skardu", "Gilgit Airport, Gilgit", "New Gwadar International Airport, Gawadar", "Dubai International Airport, Dubai", "Heathrow Airport,London", "Hartsfield-Jackson Atlanta, Atlanta", "Haneda Airport, Tokyo", "Istanbul Airport, Istanbul", "Changi Airport, Singapore\t", "Hamad International Airport, Doha", "Charles de Gaulle Airport, Paris", "John F. Kennedy International,New York", "Incheon International Airport, Seoul" });
            comboBox2.Location = new Point(947, 813);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(480, 40);
            comboBox2.TabIndex = 4;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(128, 128, 255);
            button1.Font = new Font("Segoe UI", 13.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(947, 898);
            button1.Name = "button1";
            button1.Size = new Size(480, 111);
            button1.TabIndex = 5;
            button1.Text = "Search";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // flowLayoutPanel
            // 
            flowLayoutPanel.Location = new Point(86, 1088);
            flowLayoutPanel.Name = "flowLayoutPanel";
            flowLayoutPanel.Size = new Size(2390, 442);
            flowLayoutPanel.TabIndex = 6;
            // 
            // Destination
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2564, 1559);
            Controls.Add(flowLayoutPanel);
            Controls.Add(button1);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(pictureBox1);
            Name = "Destination";
            Text = "Search";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox pictureBox1;
        private Label label1;
        private Label label2;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private Button button1;
        private FlowLayoutPanel flowLayoutPanel;
    }
}