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
    public partial class BorrowRequest : Form
    {
        
        private string connectionString = "Server=localhost;Database=db_library;Uid=root;Pwd=;Allow Zero Datetime=True;Convert Zero Datetime=True;";

        public BorrowRequest()
        {
            InitializeComponent();

    
            this.Load += BorrowRequest_Load;
        }

   
        private void BorrowRequest_Load(object sender, EventArgs e)
        {
            LoadBorrowRequestData();
        }

  
        private void LoadBorrowRequestData()
        {
            try
            {
              
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT * FROM borrowrequest";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataAdapter adapter = new MySqlDataAdapter(cmd))
                        {
                           
                            DataTable dt = new DataTable();

                        
                            adapter.Fill(dt);

                            
                            dataGridView1.DataSource = dt;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                
                MessageBox.Show("An error occurred: " + ex.Message);
            }
        }
    }
}
