namespace ARSTry1
{
    partial class AdminLogin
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
            label1 = new Label();
            label2 = new Label();
            txtAdminID = new TextBox();
            label3 = new Label();
            txtPassword = new TextBox();
            btnAdminLogin = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 31.875F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.ForeColor = Color.FromArgb(128, 128, 255);
            label1.Location = new Point(1061, 133);
            label1.Name = "label1";
            label1.Size = new Size(560, 113);
            label1.TabIndex = 0;
            label1.Text = "Admin Login";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = Color.Gray;
            label2.Location = new Point(1226, 432);
            label2.Name = "label2";
            label2.Size = new Size(233, 51);
            label2.TabIndex = 1;
            label2.Text = "ADMIN ID:";
            label2.Click += label2_Click;
            // 
            // txtAdminID
            // 
            txtAdminID.Location = new Point(1050, 517);
            txtAdminID.Name = "txtAdminID";
            txtAdminID.Size = new Size(571, 39);
            txtAdminID.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 16.125F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.ForeColor = Color.Gray;
            label3.Location = new Point(1226, 628);
            label3.Name = "label3";
            label3.Size = new Size(274, 59);
            label3.TabIndex = 3;
            label3.Text = "PASSWORD:";
            // 
            // txtPassword
            // 
            txtPassword.Location = new Point(1050, 704);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(571, 39);
            txtPassword.TabIndex = 4;
            // 
            // btnAdminLogin
            // 
            btnAdminLogin.BackColor = Color.FromArgb(128, 128, 255);
            btnAdminLogin.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnAdminLogin.ForeColor = Color.White;
            btnAdminLogin.Location = new Point(1050, 829);
            btnAdminLogin.Name = "btnAdminLogin";
            btnAdminLogin.Size = new Size(571, 80);
            btnAdminLogin.TabIndex = 5;
            btnAdminLogin.Text = "LOGIN";
            btnAdminLogin.UseVisualStyleBackColor = false;
            btnAdminLogin.Click += btnAdminLogin_Click;
            // 
            // AdminLogin
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(2480, 1559);
            Controls.Add(btnAdminLogin);
            Controls.Add(txtPassword);
            Controls.Add(label3);
            Controls.Add(txtAdminID);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "AdminLogin";
            Text = "AdminLogin";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtAdminID;
        private Label label3;
        private TextBox txtPassword;
        private Button btnAdminLogin;
    }
}