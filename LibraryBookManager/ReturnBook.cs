using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LibraryBookManager
{
    public partial class ReturnBook : Form
    {
        private string connectionString = "server=localhost;uid=root;pwd=;database=db_library;";

        public ReturnBook()
        {
            InitializeComponent();
            dataGridView1.ReadOnly = true;
            dataGridView1.CellClick += dataGridView1_CellClick;
        }

        private void btnSearchStudent_Click(object sender, EventArgs e)
        {
            SearchStudentRecords();
        }

        private void SearchStudentRecords()
        {
            string searchID = txtSearchBar.Text.Trim();

            if (string.IsNullOrEmpty(searchID))
            {
                dataGridView1.DataSource = null;
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = @"SELECT IssueID, StudentID, BookName, IssueDate, ReturnDate FROM issuebook WHERE StudentID = @StudentID";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", searchID);
                        MySqlDataAdapter da = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);
                        dataGridView1.DataSource = dt;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching student records: " + ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            SearchStudentRecords();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            txtSearchBar.Clear();
            dataGridView1.DataSource = null;
            txtBKName.Clear();
            txtBIDate.Clear();
            dtpReturn.Value = DateTime.Now;
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null || dataGridView1.CurrentRow.Index < 0)
            {
                MessageBox.Show("Please select a record from the Data Grid first.");
                return;
            }

            try
            {
                DataGridViewRow row = dataGridView1.CurrentRow;
                int issueID = Convert.ToInt32(row.Cells["IssueID"].Value);
                string studentID = row.Cells["StudentID"].Value.ToString();

                DateTime parsedIssueDate;
                bool isValidDate = DateTime.TryParse(txtBIDate.Text.Trim(), out parsedIssueDate);
                if (!isValidDate)
                {
                    MessageBox.Show("Invalid Issue Date format.");
                    return;
                }

                string mysqlIssueDate = parsedIssueDate.ToString("yyyy-MM-dd HH:mm:ss");
                DateTime returnDate = dtpReturn.Value;
                string mysqlReturnDate = returnDate.ToString("yyyy-MM-dd HH:mm:ss");
                string bookName = txtBKName.Text.Trim();

                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string insertQuery = @"INSERT INTO returnedbook (IssueID, StudentID, BookName, IssueDate, ReturnDate) VALUES (@IssueID, @StudentID, @BookName, @IssueDate, @ReturnDate)";

                    using (MySqlCommand cmd = new MySqlCommand(insertQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@IssueID", issueID);
                        cmd.Parameters.AddWithValue("@StudentID", studentID);
                        cmd.Parameters.AddWithValue("@BookName", bookName);
                        cmd.Parameters.AddWithValue("@IssueDate", mysqlIssueDate);
                        cmd.Parameters.AddWithValue("@ReturnDate", mysqlReturnDate);
                        cmd.ExecuteNonQuery();
                    }

                    string deleteQuery = "DELETE FROM issuebook WHERE IssueID = @IssueID";
                    using (MySqlCommand deleteCmd = new MySqlCommand(deleteQuery, conn))
                    {
                        deleteCmd.Parameters.AddWithValue("@IssueID", issueID);
                        deleteCmd.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Book Returned Successfully!");
                SearchStudentRecords();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error returning book: " + ex.Message);
            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                if (row.Cells["BookName"].Value != null)
                {
                    txtBKName.Text = row.Cells["BookName"].Value.ToString();
                }
                if (row.Cells["IssueDate"].Value != null)
                {
                    txtBIDate.Text = row.Cells["IssueDate"].Value.ToString();
                }
            }
        }
    }
}
