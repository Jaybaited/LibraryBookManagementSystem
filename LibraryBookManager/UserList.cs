using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LibraryBookManager
{
    public partial class UserList : Form
    {
       
        private string connectionString =
            "server=localhost;port=3306;database=db_library;user=root;password=;";

        public UserList()
        {
            InitializeComponent();

            
            dataGridView1.AutoGenerateColumns = true;
        }


        private void LoadAllUsers()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                   
                    string query = "SELECT * FROM userinfo";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                      
                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);

                       
                        MessageBox.Show("Rows retrieved: " + dt.Rows.Count);

                        
                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading user list: " + ex.Message);
            }
        }

        private void UserList_Load(object sender, EventArgs e)
        {
            LoadAllUsers();
        }
    }
}
