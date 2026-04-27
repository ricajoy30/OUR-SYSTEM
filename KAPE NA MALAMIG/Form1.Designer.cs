namespace COFFEE_SYSTEM
{
    partial class Form1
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
            panel1 = new Panel();
            label6 = new Label();
            pictureBox1 = new PictureBox();
            label5 = new Label();
            btnRegister = new Button();
            close = new Label();
            label2 = new Label();
            label3 = new Label();
            txtSLogIn_username = new TextBox();
            txtLogin_Password = new TextBox();
            label4 = new Label();
            cbLogIn_ShowPassword = new CheckBox();
            btnLogin = new Button();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(label6);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(btnRegister);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(331, 445);
            panel1.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(12, 176);
            label6.Name = "label6";
            label6.Size = new Size(298, 18);
            label6.TabIndex = 12;
            label6.Text = "KAPE SHOP MANAGEMENT SYSTEM";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.images_removebg_preview;
            pictureBox1.Location = new Point(107, 61);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 100);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(84, 381);
            label5.Name = "label5";
            label5.Size = new Size(159, 18);
            label5.TabIndex = 10;
            label5.Text = "Create an Account";
            // 
            // btnRegister
            // 
            btnRegister.BackColor = SystemColors.ActiveCaption;
            btnRegister.FlatStyle = FlatStyle.Flat;
            btnRegister.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegister.ForeColor = Color.White;
            btnRegister.Location = new Point(30, 402);
            btnRegister.Name = "btnRegister";
            btnRegister.Size = new Size(260, 31);
            btnRegister.TabIndex = 9;
            btnRegister.Text = "REGISTER";
            btnRegister.UseVisualStyleBackColor = false;
            btnRegister.Click += btnRegister_Click;
            // 
            // close
            // 
            close.AutoSize = true;
            close.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            close.Location = new Point(639, 9);
            close.Name = "close";
            close.Size = new Size(18, 18);
            close.TabIndex = 1;
            close.Text = "X";
            close.Click += close_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(355, 107);
            label2.Name = "label2";
            label2.Size = new Size(83, 22);
            label2.TabIndex = 2;
            label2.Text = "SIGN IN";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(355, 156);
            label3.Name = "label3";
            label3.Size = new Size(88, 17);
            label3.TabIndex = 3;
            label3.Text = "Username:";
            // 
            // txtSLogIn_username
            // 
            txtSLogIn_username.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtSLogIn_username.Location = new Point(358, 181);
            txtSLogIn_username.Name = "txtSLogIn_username";
            txtSLogIn_username.Size = new Size(268, 24);
            txtSLogIn_username.TabIndex = 4;
            // 
            // txtLogin_Password
            // 
            txtLogin_Password.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtLogin_Password.Location = new Point(358, 243);
            txtLogin_Password.Name = "txtLogin_Password";
            txtLogin_Password.PasswordChar = '*';
            txtLogin_Password.Size = new Size(268, 24);
            txtLogin_Password.TabIndex = 6;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(355, 218);
            label4.Name = "label4";
            label4.Size = new Size(85, 17);
            label4.TabIndex = 5;
            label4.Text = "Password:";
            // 
            // cbLogIn_ShowPassword
            // 
            cbLogIn_ShowPassword.AutoSize = true;
            cbLogIn_ShowPassword.Font = new Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbLogIn_ShowPassword.Location = new Point(359, 281);
            cbLogIn_ShowPassword.Name = "cbLogIn_ShowPassword";
            cbLogIn_ShowPassword.Size = new Size(143, 21);
            cbLogIn_ShowPassword.TabIndex = 7;
            cbLogIn_ShowPassword.Text = "Show Password";
            cbLogIn_ShowPassword.UseVisualStyleBackColor = true;
            cbLogIn_ShowPassword.CheckedChanged += cbLogIn_ShowPassword_CheckedChanged;
            // 
            // btnLogin
            // 
            btnLogin.BackColor = SystemColors.ActiveCaption;
            btnLogin.ForeColor = Color.White;
            btnLogin.Location = new Point(358, 350);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(85, 31);
            btnLogin.TabIndex = 8;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click_1;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(669, 445);
            Controls.Add(btnLogin);
            Controls.Add(cbLogIn_ShowPassword);
            Controls.Add(txtLogin_Password);
            Controls.Add(label4);
            Controls.Add(txtSLogIn_username);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(close);
            Controls.Add(panel1);
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            Load += Form1_Load;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label close;
        private Label label2;
        private Label label3;
        private TextBox txtSLogIn_username;
        private TextBox txtLogin_Password;
        private Label label4;
        private CheckBox cbLogIn_ShowPassword;
        private Label label5;
        private Button btnRegister;
        private Label label6;
        private PictureBox pictureBox1;
        private Button btnLogin;
    }
}
