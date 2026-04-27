using MySql.Data.MySqlClient;
using System.Data;
namespace COFFEE_SYSTEM
{
    public partial class Form1 : Form
    {
        MySqlConnection connect = new MySqlConnection(@"");
        public Form1()
        {
            InitializeComponent();
        }

        private void close_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }



        private void btnRegister_Click(object sender, EventArgs e)
        {
            RegisterForm regform = new RegisterForm();
            regform.Show();
            this.Hide();
        }

        private void cbLogIn_ShowPassword_CheckedChanged(object sender, EventArgs e)
        {

            txtLogin_Password.PasswordChar = cbLogIn_ShowPassword.Checked ? '\0' : '*';
        }
        public bool emptyFields() // this is from yt
        {
            if (txtSLogIn_username.Text == "" || txtLogin_Password.Text == "")
            {
                return true;
            }
            else
            {
                return false;
            }
        }

      

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnLogin_Click_1(object sender, EventArgs e)
        {
            if (emptyFields())
            {
                MessageBox.Show("All fields are required to be filled.", "Error Message", MessageBoxButtons.OK);
            }
            else
            {
                if (connect.State == ConnectionState.Closed)
                try
                {
                        connect.Open();
                        string selectAccount = "SELECT FROM users WHERE username= @usern AND password= pass AND status= @status";
                        
                        using(MySqlCommand cmd= new MySqlCommand(selectAccount, connect))
                        {
                            cmd.Parameters.AddWithValue("@usern", txtSLogIn_username.Text.Trim());
                            cmd.Parameters.AddWithValue("@pass", txtLogin_Password.Text.Trim());
                            cmd.Parameters.AddWithValue("@status", "active");

                            MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                            DataTable table= new  DataTable();
                            adapter.Fill(table);
                            if (table.Rows.Count >=1)
                            {
                                MessageBox.Show("Login Successfully!:","Information Message", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Incorrect Username/Password or there's no Admin Approval.", "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }

                        }
                }
                catch (Exception ex)
                {
                  MessageBox.Show("Connection failed:" + ex, "Error Message", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                    finally 
                { 
                   connect.Close();
                }
            }
        }
    }
}
