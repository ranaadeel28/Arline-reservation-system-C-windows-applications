namespace ARSTry1
{
    partial class Signup_Form
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Signup_Form));
            label1 = new Label();
            label2 = new Label();
            Login_link = new LinkLabel();
            label3 = new Label();
            textBox1 = new TextBox();
            label4 = new Label();
            textBox2 = new TextBox();
            label5 = new Label();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            label6 = new Label();
            button1 = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Cambria", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(101, 98, 223);
            label1.Location = new Point(189, 77);
            label1.Name = "label1";
            label1.Size = new Size(464, 57);
            label1.TabIndex = 0;
            label1.Text = "Create New Account";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI Black", 10.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.ActiveBorder;
            label2.Location = new Point(213, 134);
            label2.Name = "label2";
            label2.Size = new Size(280, 37);
            label2.TabIndex = 1;
            label2.Text = "Already Registered?";
            // 
            // Login_link
            // 
            Login_link.AutoSize = true;
            Login_link.LinkColor = Color.Blue;
            Login_link.Location = new Point(484, 139);
            Login_link.Name = "Login_link";
            Login_link.Size = new Size(160, 32);
            Login_link.TabIndex = 2;
            Login_link.TabStop = true;
            Login_link.Text = "Log in here.....";
            Login_link.VisitedLinkColor = Color.Brown;
            Login_link.LinkClicked += Login_link_LinkClicked;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = SystemColors.AppWorkspace;
            label3.Location = new Point(337, 190);
            label3.Name = "label3";
            label3.Size = new Size(156, 40);
            label3.TabIndex = 3;
            label3.Text = "Full Name";
            // 
            // textBox1
            // 
            textBox1.BackColor = SystemColors.Menu;
            textBox1.Location = new Point(225, 233);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(376, 39);
            textBox1.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.ForeColor = SystemColors.ButtonShadow;
            label4.Location = new Point(367, 295);
            label4.Name = "label4";
            label4.Size = new Size(91, 40);
            label4.TabIndex = 5;
            label4.Text = "Email";
            // 
            // textBox2
            // 
            textBox2.BackColor = SystemColors.Menu;
            textBox2.Location = new Point(225, 338);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(376, 39);
            textBox2.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.AppWorkspace;
            label5.Location = new Point(346, 393);
            label5.Name = "label5";
            label5.Size = new Size(147, 40);
            label5.TabIndex = 7;
            label5.Text = "Password";
            // 
            // textBox3
            // 
            textBox3.BackColor = SystemColors.Control;
            textBox3.Location = new Point(225, 436);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(376, 39);
            textBox3.TabIndex = 8;
            // 
            // textBox4
            // 
            textBox4.BackColor = SystemColors.ButtonFace;
            textBox4.ForeColor = SystemColors.ActiveCaptionText;
            textBox4.Location = new Point(225, 562);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(376, 39);
            textBox4.TabIndex = 9;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.ForeColor = SystemColors.ActiveBorder;
            label6.Location = new Point(295, 507);
            label6.Name = "label6";
            label6.Size = new Size(258, 40);
            label6.TabIndex = 10;
            label6.Text = "Passport Number";
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(101, 98, 223);
            button1.Font = new Font("Segoe UI", 10.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = SystemColors.ButtonHighlight;
            button1.Location = new Point(295, 646);
            button1.Name = "button1";
            button1.Size = new Size(242, 46);
            button1.TabIndex = 11;
            button1.Text = "Sign up";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // Signup_Form
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLightLight;
            ClientSize = new Size(994, 832);
            Controls.Add(button1);
            Controls.Add(label6);
            Controls.Add(textBox4);
            Controls.Add(textBox3);
            Controls.Add(label5);
            Controls.Add(textBox2);
            Controls.Add(label4);
            Controls.Add(textBox1);
            Controls.Add(label3);
            Controls.Add(Login_link);
            Controls.Add(label2);
            Controls.Add(label1);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "Signup_Form";
            Text = "Signup Form";
            WindowState = FormWindowState.Maximized;
            Load += Signup_Form_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private LinkLabel Login_link;
        private Label label3;
        private TextBox textBox1;
        private Label label4;
        private TextBox textBox2;
        private Label label5;
        private TextBox textBox3;
        private TextBox textBox4;
        private Label label6;
        private Button button1;
    }
}
