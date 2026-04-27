namespace COFFEE_SYSTEM
{
    partial class RegisterForm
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
            btnRegister_SignUp = new Button();
            cbRegister_ShowPassword = new CheckBox();
            txtRegister_Password = new TextBox();
            label4 = new Label();
            txtRegister_username = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label6 = new Label();
            pictureBox1 = new PictureBox();
            label5 = new Label();
            btnRegister_SignIn = new Button();
            panel1 = new Panel();
            close = new Label();
            txtRegister_CPassword = new TextBox();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // btnRegister_SignUp
            // 
            btnRegister_SignUp.BackColor = SystemColors.ActiveCaption;
            btnRegister_SignUp.FlatStyle = FlatStyle.Flat;
            btnRegister_SignUp.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegister_SignUp.ForeColor = Color.White;
            btnRegister_SignUp.Location = new Point(355, 358);
            btnRegister_SignUp.Name = "btnRegister_SignUp";
            btnRegister_SignUp.Size = new Size(106, 31);
            btnRegister_SignUp.TabIndex = 16;
            btnRegister_SignUp.Text = "SIGN UP";
            btnRegister_SignUp.UseVisualStyleBackColor = false;
            btnRegister_SignUp.Click += btnRegister_SignUp_Click;
            // 
            // cbRegister_ShowPassword
            // 
            cbRegister_ShowPassword.AutoSize = true;
            cbRegister_ShowPassword.Font = new Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            cbRegister_ShowPassword.Location = new Point(355, 310);
            cbRegister_ShowPassword.Name = "cbRegister_ShowPassword";
            cbRegister_ShowPassword.Size = new Size(143, 21);
            cbRegister_ShowPassword.TabIndex = 15;
            cbRegister_ShowPassword.Text = "Show Password";
            cbRegister_ShowPassword.UseVisualStyleBackColor = true;
            cbRegister_ShowPassword.CheckedChanged += cbRegister_ShowPassword_CheckedChanged;
            // 
            // txtRegister_Password
            // 
            txtRegister_Password.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRegister_Password.Location = new Point(354, 222);
            txtRegister_Password.Name = "txtRegister_Password";
            txtRegister_Password.PasswordChar = '*';
            txtRegister_Password.Size = new Size(268, 24);
            txtRegister_Password.TabIndex = 14;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(354, 202);
            label4.Name = "label4";
            label4.Size = new Size(85, 17);
            label4.TabIndex = 13;
            label4.Text = "Password:";
            // 
            // txtRegister_username
            // 
            txtRegister_username.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRegister_username.Location = new Point(351, 160);
            txtRegister_username.Name = "txtRegister_username";
            txtRegister_username.Size = new Size(268, 24);
            txtRegister_username.TabIndex = 12;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(351, 140);
            label3.Name = "label3";
            label3.Size = new Size(88, 17);
            label3.TabIndex = 11;
            label3.Text = "Username:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(351, 96);
            label2.Name = "label2";
            label2.Size = new Size(110, 22);
            label2.TabIndex = 10;
            label2.Text = "REGISTER";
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
            label5.Location = new Point(52, 381);
            label5.Name = "label5";
            label5.Size = new Size(220, 18);
            label5.TabIndex = 10;
            label5.Text = " Already have an account?";
            // 
            // btnRegister_SignIn
            // 
            btnRegister_SignIn.BackColor = SystemColors.ActiveCaption;
            btnRegister_SignIn.FlatStyle = FlatStyle.Flat;
            btnRegister_SignIn.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            btnRegister_SignIn.ForeColor = Color.White;
            btnRegister_SignIn.Location = new Point(30, 402);
            btnRegister_SignIn.Name = "btnRegister_SignIn";
            btnRegister_SignIn.Size = new Size(260, 31);
            btnRegister_SignIn.TabIndex = 9;
            btnRegister_SignIn.Text = "SIGN IN";
            btnRegister_SignIn.UseVisualStyleBackColor = false;
            btnRegister_SignIn.Click += btnRegister_SignIn_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(label6);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(btnRegister_SignIn);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(331, 445);
            panel1.TabIndex = 9;
            // 
            // close
            // 
            close.AutoSize = true;
            close.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            close.Location = new Point(639, 9);
            close.Name = "close";
            close.Size = new Size(18, 18);
            close.TabIndex = 17;
            close.Text = "X";
            close.Click += close_Click;
            // 
            // txtRegister_CPassword
            // 
            txtRegister_CPassword.Font = new Font("Microsoft Sans Serif", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            txtRegister_CPassword.Location = new Point(355, 280);
            txtRegister_CPassword.Name = "txtRegister_CPassword";
            txtRegister_CPassword.PasswordChar = '*';
            txtRegister_CPassword.Size = new Size(268, 24);
            txtRegister_CPassword.TabIndex = 19;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(355, 260);
            label7.Name = "label7";
            label7.Size = new Size(147, 17);
            label7.TabIndex = 18;
            label7.Text = "Confirm Password:";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(669, 445);
            Controls.Add(txtRegister_CPassword);
            Controls.Add(label7);
            Controls.Add(close);
            Controls.Add(btnRegister_SignUp);
            Controls.Add(cbRegister_ShowPassword);
            Controls.Add(txtRegister_Password);
            Controls.Add(label4);
            Controls.Add(txtRegister_username);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(panel1);
            ForeColor = SystemColors.ControlText;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnRegister_SignUp;
        private CheckBox cbRegister_ShowPassword;
        private TextBox txtRegister_Password;
        private Label label4;
        private TextBox txtRegister_username;
        private Label label3;
        private Label label2;
        private Label label6;
        private PictureBox pictureBox1;
        private Label label5;
        private Button btnRegister_SignIn;
        private Panel panel1;
        private Label close;
        private TextBox txtRegister_CPassword;
        private Label label7;
    }
}