using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;


namespace LibraryBookManager
{
    public partial class LoginForm : Form
    {

        public LoginForm()

        {
            InitializeComponent();
            TestConnection();
        }
        private void TestConnection()
        {
           
            
        }
        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }




        private void txtPassword_MouseEnter(object sender, EventArgs e)
        {
            if (txtPassword.Text == "Password")
            {
                txtPassword.Clear();
                txtPassword.PasswordChar = '*';
            }
        }

        private void txtUsername_MouseEnter(object sender, EventArgs e)
        {
            if (txtUsername.Text == "Username")
            {
                txtUsername.Clear();
            }
        }

        private void closeButton_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Sure ka na d'yan perds??", "   ", MessageBoxButtons.YesNo,MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {

                Application.Exit();
            }

        }


        private void loginButton_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtUsername.Text) || string.IsNullOrEmpty(txtPassword.Text))
            {
                MessageBox.Show("Please input Username and Password", "Error");
                return;
            }

            string connectionString = "server=localhost;port=3306;username=root;password=;database=db_library;";

            using (MySqlConnection connection = new MySqlConnection(connectionString))
            {
                try
                {
                    connection.Open();
                    string selectQuery = "SELECT * FROM userinfo WHERE Username = @username AND Password = @password";
                    using (MySqlCommand command = new MySqlCommand(selectQuery, connection))
                    {
                        command.Parameters.AddWithValue("@username", txtUsername.Text);
                        command.Parameters.AddWithValue("@password", txtPassword.Text);

                        using (MySqlDataReader mdr = command.ExecuteReader())
                        {
                            if (mdr.Read())
                            {
                                
                                string accountType = mdr["AccountType"].ToString();

                               
                                mdr.Close();

                                string updateQuery = "UPDATE userinfo SET LastLogin = NOW() WHERE Username = @username";
                                using (MySqlCommand updateCommand = new MySqlCommand(updateQuery, connection))
                                {
                                    updateCommand.Parameters.AddWithValue("@username", txtUsername.Text);
                                    updateCommand.ExecuteNonQuery();
                                }

                                MessageBox.Show("Login Successful!");
                                this.Hide();

                               
                                if (accountType.Equals("Admin", StringComparison.OrdinalIgnoreCase))
                                {
                                    MainAdminForm frmAdmin = new MainAdminForm();
                                    frmAdmin.ShowDialog();
                                }
                                else
                                {
                                    MainUserForm frmUser = new MainUserForm();
                                    frmUser.ShowDialog();
                                }
                            }
                            else
                            {
                                MessageBox.Show("Incorrect Login Information! Try again.");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error");
                }
            }
        }




        private void registerButton_Click(object sender, EventArgs e)
        {
            this.Hide();
            SignUpForm frm3 = new SignUpForm();
            frm3.ShowDialog();

        }

        private void showPassCheckbox1_CheckedChanged(object sender, EventArgs e)
        {

            if (showPassCheckbox1.Checked)
            {
                string a = txtPassword.Text;
                txtPassword.PasswordChar = '\0';
            }
            else
            {
                txtPassword.PasswordChar = '*';
            }
        }

       

        private void txtUsername_MouseLeave(object sender, EventArgs e)
        {
            if (txtUsername.Text.Length  <= 0)
            {
                txtUsername.Text = "Username";
            }
            this.ActiveControl = null;


        }

        private void txtUsername_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void txtUsername_MouseHover(object sender, EventArgs e)
        {
            if (txtUsername.Text.Length == 0)
            txtUsername.Clear();
        }

        private void txtUsername_Enter(object sender, EventArgs e)
        {
           
        }

        private void txtPassword_MouseHover(object sender, EventArgs e)
        {
            if (txtPassword.Text.Length == 0)
            txtPassword.Clear();
        }

        private void txtPassword_MouseLeave(object sender, EventArgs e)
        {
            




        }

        private void txtPassword_TextChanged(object sender, EventArgs e)
        {
            txtPassword.PasswordChar = '*';
        }
    }
}