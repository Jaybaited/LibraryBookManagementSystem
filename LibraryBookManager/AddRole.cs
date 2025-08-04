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

namespace LibraryBookManager
{
    public partial class AddRole : Form
    {
     
        private string connectionString = "server=localhost;port=3306;database=db_library;user=root;password=;";

        public AddRole()
        {
            InitializeComponent();
        }

      
        private void AddRole_Load(object sender, EventArgs e)
        {
            cmbType.Items.Clear();
            cmbType.Items.Add("Admin");
            cmbType.Items.Add("Librarian");
        }

      
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close(); 
        }

        private void btnApply_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txtUser.Text))
            {
                MessageBox.Show("Please enter a username.");
                return;
            }

            if (cmbType.SelectedIndex < 0)
            {
                MessageBox.Show("Please select an account type (Admin or Librarian).");
                return;
            }

          
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "UPDATE userinfo SET AccountType = @role WHERE Username = @username";
                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@role", cmbType.SelectedItem.ToString());
                        cmd.Parameters.AddWithValue("@username", txtUser.Text);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("User role updated successfully!");
                            this.Close();
                        }
                        else
                        {
                            MessageBox.Show("No user found with that username.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating user role: " + ex.Message);
            }
        }

      
        private void closeButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
