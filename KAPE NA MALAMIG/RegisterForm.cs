using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace COFFEE_SYSTEM
{
    public partial class RegisterForm : Form
    {
        MySqlConnection connect = new(@"server=localhost;database=cafe;uid=root;pwd=;");
        public RegisterForm()
        {
            InitializeComponent();
        }

        public RegisterForm(MySqlConnection connect)
        {
            this.connect = connect;

        }

        private void close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void btnRegister_SignIn_Click(object sender, EventArgs e)
        {
            Form1 SignInForm = new Form1();
            SignInForm.Show();
            this.Hide();
        }

        private void cbRegister_ShowPassword_CheckedChanged(object sender, EventArgs e)
        {
            txtRegister_Password.PasswordChar = cbRegister_ShowPassword.Checked ? '\0' : '*';
            txtRegister_CPassword.PasswordChar = cbRegister_ShowPassword.Checked ? '\0' : '*';
        }
        public bool emptyFields()
        {
            if (txtRegister_username.Text == "" || txtRegister_Password.Text == "" || txtRegister_CPassword.Text == "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }
        private void btnRegister_SignUp_Click(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required to be filled", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            else
            {
                if (connect.State == ConnectionState.Closed)
                {
                    try
                    {
                        connect.Open();

                        // Check if username already exists
                        string selectUsername = "SELECT * FROM users WHERE username=@usern";
                        using (MySqlCommand checkUsername = new MySqlCommand(selectUsername, connect))

                        {
                            checkUsername.Parameters.AddWithValue("@usern", txtRegister_username.Text.Trim());

                            MySqlDataAdapter adapter = new MySqlDataAdapter(checkUsername);
                            DataTable table = new DataTable();
                            adapter.Fill(table);

                            // Detect if at least 1 matching username exists
                            if (table.Rows.Count >= 1)
                            {
                                string usern = txtRegister_username.Text.Substring(0, 1).ToUpper() + txtRegister_username.Text.Substring(1);
                                MessageBox.Show(usern + " is already taken.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else if (txtRegister_Password.Text != txtRegister_CPassword.Text)
                            {
                                MessageBox.Show("Password does not match.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else if (txtRegister_Password.Text.Length < 8)
                            {
                                MessageBox.Show("Invalid password, at least 8 characters are needed.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                            else
                            {
                                // Insert new user
                                string insertdata = "INSERT INTO users (username, password, profile_image, role, status, date_reg) VALUES(@usern, @pass, @image, @role, @status, @date_reg)";

                                DateTime today = DateTime.Now; // Use DateTime.Now to get exact time

                                using (MySqlCommand cmd = new MySqlCommand(insertdata, connect))
                                {
                                    cmd.Parameters.AddWithValue("@usern", txtRegister_username.Text.Trim());
                                    cmd.Parameters.AddWithValue("@pass", txtRegister_Password.Text.Trim());
                                    cmd.Parameters.AddWithValue("@image", DBNull.Value);
                                    cmd.Parameters.AddWithValue("@role", "Cashier");
                                    cmd.Parameters.AddWithValue("@status", "Approval");
                                    cmd.Parameters.AddWithValue("@date_reg", today);

                                    cmd.ExecuteNonQuery();
                                    MessageBox.Show("Registered successfully!", "Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                                    Form1 loginform = new Form1();
                                    loginform.Show();
                                    
                                    this.Hide();
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Connection Failed: " + ex.Message, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        // Ensure connection is always closed
                        if (connect.State == ConnectionState.Open)
                        {
                            connect.Close();
                        }
                    }
                }
            }
        }
    }
}