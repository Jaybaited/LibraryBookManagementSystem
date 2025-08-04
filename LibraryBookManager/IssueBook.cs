using System;
using System.Data;
using System.Windows.Forms;

using MySql.Data.MySqlClient;

namespace LibraryBookManager
{
    public partial class IssueBook : Form
    {
    
        string connectionString = "server=localhost;port=3306;username=root;password=;database=db_library;";

        public IssueBook()
        {
            InitializeComponent();

        
            LoadBookNames();
        }

       
        private void LoadBookNames()
        {
            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();
                    string query = "SELECT bName FROM newbook"; 
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            while (dr.Read())
                            {
                                cmbBookName.Items.Add(dr["bName"].ToString());
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading book names: " + ex.Message);
            }
        }

  
        private void textBox7_TextChanged(object sender, EventArgs e)
        {
        }

 
        private void btnSearchStudent_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSearchBar.Text))
            {
                MessageBox.Show("Please enter a Student ID to search.");
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();
              
                    string query = "SELECT * FROM studentinfo WHERE StudentID = @StudentID LIMIT 1";
                    using (MySqlCommand cmd = new MySqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@StudentID", txtSearchBar.Text.Trim());
                        using (MySqlDataReader dr = cmd.ExecuteReader())
                        {
                            if (dr.Read())
                            {
                      
                                txtStudentName.Text = dr["StudentName"].ToString();
                                txtStudentID.Text = dr["StudentID"].ToString();
                                txtStudentCourse.Text = dr["StudentCourse"].ToString();
                                txtStudentYear.Text = dr["StudentYear"].ToString();
                                txtStudentEmail.Text = dr["StudentEmail"].ToString();
                                txtStudentContact.Text = dr["StudentContact"].ToString();
                            }
                            else
                            {
                                MessageBox.Show("No student found with that ID.");
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error searching student: " + ex.Message);
            }
        }

 

        private void btnRefresh_Click(object sender, EventArgs e)
        {
       
            txtSearchBar.Clear();
            txtStudentName.Clear();
            txtStudentID.Clear();
            txtStudentCourse.Clear();
            txtStudentYear.Clear();
            txtStudentEmail.Clear();
            txtStudentContact.Clear();

   
            cmbBookName.SelectedIndex = -1;
            dateTimePicker1.Value = DateTime.Now;
        }

   
        private void btnExit_Click(object sender, EventArgs e)
        {
     
            this.Close();
        }

  
        private void btnIssueBook_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtStudentID.Text))
            {
                MessageBox.Show("Please search and select a student first.");
                return;
            }

            if (cmbBookName.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a book to issue.");
                return;
            }

            try
            {
                using (MySqlConnection con = new MySqlConnection(connectionString))
                {
                    con.Open();

                    string checkQuery = "SELECT COUNT(*) FROM issuebook WHERE StudentID = @StudentID";
                    using (MySqlCommand checkCmd = new MySqlCommand(checkQuery, con))
                    {
                        checkCmd.Parameters.AddWithValue("@StudentID", txtStudentID.Text.Trim());
                        int issuedCount = Convert.ToInt32(checkCmd.ExecuteScalar());
                        if (issuedCount > 0)
                        {
                            MessageBox.Show("A book has already been issued for this student.");
                            return;
                        }
                    }

                    string insertQuery = "INSERT INTO issuebook (StudentID, BookName, IssueDate) " +
                                         "VALUES (@StudentID, @BookName, @IssueDate)";
                    using (MySqlCommand insertCmd = new MySqlCommand(insertQuery, con))
                    {
                        insertCmd.Parameters.AddWithValue("@StudentID", txtStudentID.Text.Trim());
                        insertCmd.Parameters.AddWithValue("@BookName", cmbBookName.SelectedItem.ToString());
                        insertCmd.Parameters.AddWithValue("@IssueDate", dateTimePicker1.Value);

                        insertCmd.ExecuteNonQuery();
                    }

                    string deleteQuery = "DELETE FROM borrowrequest WHERE StudentID = @StudentID AND BookName = @BookName";
                    using (MySqlCommand deleteCmd = new MySqlCommand(deleteQuery, con))
                    {
                        deleteCmd.Parameters.AddWithValue("@StudentID", txtStudentID.Text.Trim());
                        deleteCmd.Parameters.AddWithValue("@BookName", cmbBookName.SelectedItem.ToString());

                        int rowsAffected = deleteCmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record removed from borrowrequest table as well.");
                        }
                    }
                }

                MessageBox.Show("Book issued successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error issuing book: " + ex.Message);
            }
        }


        private void txtSearchBar_TextChanged(object sender, EventArgs e)
        {
        }

        private void txtStudentContact_TextChanged(object sender, EventArgs e)
        {
        }
    }
}
