using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient; 
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LibraryBookManager
{
    public partial class ViewBook : Form
    {
        private string connectionString = "datasource=localhost;port=3306;username=root;database=db_library;password=";

        public ViewBook()
        {
            InitializeComponent();
        }

 
        int bid;

        private void ViewBook_Load(object sender, EventArgs e)
        {
            try
            {

                dataGridView1.DataSource = ExecuteDataTable("SELECT * FROM newbook");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];
                if (row.Cells["bId"].Value != null)
                {
                    bid = Convert.ToInt32(row.Cells["bId"].Value.ToString());

                    txtBookName.Text = row.Cells["bName"].Value.ToString();
                    txtAuthorName.Text = row.Cells["bAuthor"].Value.ToString();
                    txtPublication.Text = row.Cells["bPubl"].Value.ToString();

                   
                    txtDisplayBar.Text = row.Cells["bName"].Value.ToString();

                    DateTime parsedDate;
                    if (DateTime.TryParse(row.Cells["bDate"].Value.ToString(), out parsedDate))
                    {
                        dateTimePicker1.Value = parsedDate;
                    }
                    else
                    {
                        dateTimePicker1.Value = DateTime.Now;
                    }

                    txtPrice.Text = row.Cells["bPrice"].Value.ToString();
                    txtQuantity.Text = row.Cells["bQuan"].Value.ToString();
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
    
            LoadData();
            txtDisplayBar.Clear();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
     
            if (bid <= 0)
            {
                MessageBox.Show("Please select a record first!", "Update Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                string query = @"UPDATE newbook SET bName=@bName, bAuthor=@bAuthor, bPubl=@bPubl, bDate=@bDate, bPrice=@bPrice, bQuan=@bQuan WHERE bId=@bId";

                MySqlParameter[] parameters = new MySqlParameter[]
                {
                    new MySqlParameter("@bName", txtBookName.Text.Trim()),
                    new MySqlParameter("@bAuthor", txtAuthorName.Text.Trim()),
                    new MySqlParameter("@bPubl", txtPublication.Text.Trim()),
                    new MySqlParameter("@bDate", dateTimePicker1.Value.ToLongDateString()),
                    new MySqlParameter("@bPrice", Convert.ToInt32(txtPrice.Text.Trim())),
                    new MySqlParameter("@bQuan", Convert.ToInt32(txtQuantity.Text.Trim())),
                    new MySqlParameter("@bId", bid)
                };

                int rowsAffected = ExecuteNonQuery(query, parameters);
                if (rowsAffected > 0)
                {
                    MessageBox.Show("Record updated successfully!", "Update",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                else
                {
                    MessageBox.Show("No record updated!", "Update Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
  
            if (bid <= 0)
            {
                MessageBox.Show("Please select a record first!", "Delete Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show("Are you sure you want to delete this record?",
                                                  "Confirm Delete",
                                                  MessageBoxButtons.YesNo,
                                                  MessageBoxIcon.Question);
            if (result == DialogResult.Yes)
            {
                try
                {
                    string query = "DELETE FROM newbook WHERE bId=@bId";
                    MySqlParameter[] parameters = new MySqlParameter[]
                    {
                        new MySqlParameter("@bId", bid)
                    };

                    int rowsAffected = ExecuteNonQuery(query, parameters);
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Record deleted successfully!", "Delete",
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("No record deleted!", "Delete Error",
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error: " + ex.Message, "Database Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            
            txtBookName.Clear();
            txtAuthorName.Clear();
            txtPublication.Clear();
            txtPrice.Clear();
            txtQuantity.Clear();
            dateTimePicker1.Value = DateTime.Now;

            bid = 0;
        }


        private void LoadData()
        {
            try
            {
                dataGridView1.DataSource = ExecuteDataTable("SELECT * FROM newbook");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void SearchData(string searchText)
        {
            try
            {
                string query = @"SELECT * FROM newbook
                                 WHERE bName LIKE @search
                                    OR bAuthor LIKE @search
                                    OR bPubl LIKE @search";
                MySqlParameter[] parameters = {
                    new MySqlParameter("@search", "%" + searchText + "%")
                };

                dataGridView1.DataSource = ExecuteDataTable(query, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSearchBar_TextChanged(object sender, EventArgs e)
        {
            SearchData(txtDisplayBar.Text.Trim());
        }

 
        private DataTable ExecuteDataTable(string query, MySqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    if (parameters != null)
                        cmd.Parameters.AddRange(parameters);

                    using (MySqlDataAdapter da = new MySqlDataAdapter(cmd))
                    {
                        da.Fill(dt);
                    }
                }
            }
            return dt;
        }

        private int ExecuteNonQuery(string query, MySqlParameter[] parameters)
        {
            using (MySqlConnection con = new MySqlConnection(connectionString))
            {
                con.Open();
                using (MySqlCommand cmd = new MySqlCommand(query, con))
                {
                    cmd.Parameters.AddRange(parameters);
                    return cmd.ExecuteNonQuery();
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
    }
}
