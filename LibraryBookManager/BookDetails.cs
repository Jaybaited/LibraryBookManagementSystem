using System;
using System.Data;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LibraryBookManager
{
    public partial class BookDetails : Form
    {
        
        private string connectionString = "Server=localhost;Database=db_library;Uid=root;Pwd=;Allow Zero Datetime=True;Convert Zero Datetime=True;";

        public BookDetails()
        {
            InitializeComponent();
        }

    
        private void LoadIssuedBooks()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = @"
                        SELECT 
                            i.IssueID AS IssueID,
                            i.StudentID AS StudentID,
                            s.StudentName AS StudentName,
                            s.StudentCourse AS StudentCourse,
                            s.StudentYear AS StudentYear,
                            s.StudentEmail AS StudentEmail,
                            s.StudentContact AS StudentContact,
                            i.BookName AS BookName,
                            i.IssueDate AS IssueDate,
                            i.ReturnDate AS ReturnDate
                        FROM issuebook i
                        JOIN studentinfo s ON i.StudentID = s.StudentID
                    ";

                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                 
                    dataGridViewIssued.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading issued books: " + ex.Message);
            }
        }

   
        private void LoadReturnedBooks()
        {
            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                   
                    string query = @"
                        SELECT 
                            r.ReturnID AS ReturnID,
                            r.IssueID AS IssueID,
                            r.StudentID AS StudentID,
                            s.StudentName AS StudentName,
                            s.StudentCourse AS StudentCourse,
                            s.StudentYear AS StudentYear,
                            s.StudentEmail AS StudentEmail,
                            s.StudentContact AS StudentContact,
                            r.BookName AS BookName,
                            r.IssueDate AS IssueDate,
                            r.ReturnDate AS ReturnDate
                        FROM returnedbook r
                        JOIN studentinfo s ON r.StudentID = s.StudentID
                    ";

                    MySqlDataAdapter da = new MySqlDataAdapter(query, conn);
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                 
                    dataGridViewReturned.DataSource = dt;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading returned books: " + ex.Message);
            }
        }

 
        private void BookDetails_Load(object sender, EventArgs e)
        {
            LoadIssuedBooks();
            LoadReturnedBooks();
        }

        private void btnRefreshIB_Click_1(object sender, EventArgs e)
        {
            LoadIssuedBooks();
        }

        private void btnRefeshRB_Click(object sender, EventArgs e)
        {
            LoadReturnedBooks();
        }
    }
}
