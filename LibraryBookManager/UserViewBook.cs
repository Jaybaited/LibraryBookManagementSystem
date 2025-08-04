using MySql.Data.MySqlClient;
using System.Data;
using System.Windows.Forms;
using System;
using System.IO;
using System.Drawing;

namespace LibraryBookManager
{
    public partial class UserViewBook : Form
    {
        // Class-level MySQL connection (re-used in FillComboBox and btnBorrow_Click).
        private MySqlConnection connection = new MySqlConnection("datasource=localhost;port=3306;username=root;database=db_library;password=");

        public UserViewBook()
        {
            InitializeComponent();
        }

        private void UserViewBook_Load(object sender, EventArgs e)
        {
            FillComboBox();
        }

        private void FillComboBox()
        {
            // Clear any existing items to avoid duplicates.
            cmbBooks.Items.Clear();

            try
            {
                connection.Open();
                string query = "SELECT bName FROM newbook";
                MySqlCommand cmd = new MySqlCommand(query, connection);
                MySqlDataReader reader = cmd.ExecuteReader();

                int count = 0;
                while (reader.Read())
                {
                    // Retrieve the value of "bName" from each row
                    string bookName = reader["bName"].ToString();
                    cmbBooks.Items.Add(bookName);
                    count++;
                }

                reader.Close();

                // If no rows were found, optionally show a message
                if (count == 0)
                {
                    MessageBox.Show("No books found in 'newbook' table.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading books: " + ex.Message);
            }
            finally
            {
                // Ensure the connection is closed if it's still open
                if (connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }

        // ----------------------------------------------------
        // 4) BORROW BUTTON CLICK:
        //    Inserts StudentID and selected BookName into `borrowrequest`.
        // ----------------------------------------------------
        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if (cmbBooks.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a book first.");
                return;
            }

            try
            {
                // Use txtStudentID's text as the current student ID
                string currentStudentId = txtStudentID.Text.Trim();

                connection.Open();

                string query = @"
                    INSERT INTO borrowrequest (StudentID, BookName)
                    VALUES (
                        (SELECT StudentId FROM userinfo WHERE StudentID = @studentid LIMIT 1),
                        (SELECT bName FROM newbook WHERE bName = @bookName LIMIT 1)
                    )";

                MySqlCommand cmd = new MySqlCommand(query, connection);

                // Correctly pass the student ID parameter
                cmd.Parameters.AddWithValue("@studentid", currentStudentId);
                // Use the selected book name from cmbBooks
                cmd.Parameters.AddWithValue("@bookName", cmbBooks.SelectedItem.ToString());

                cmd.ExecuteNonQuery();
                connection.Close();

                MessageBox.Show("Book borrowed successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error borrowing book: " + ex.Message);
            }
        }

        // ----------------------------------------------------
        // 5) CANCEL BUTTON CLICK:
        //    Closes the form.
        // ----------------------------------------------------
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void cmbBooks_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtBookName.Text = cmbBooks.SelectedItem.ToString();
            txtBookName.Text = cmbBooks.SelectedItem.ToString();

            // New code to load and display the image for the selected book
            string selectedBook = cmbBooks.SelectedItem.ToString();
            try
            {
                connection.Open();
                string query = "SELECT bImage FROM newbook WHERE bName = @bname LIMIT 1";
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.Parameters.AddWithValue("@bname", selectedBook);

                MySqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    if (reader["bImage"] != DBNull.Value)
                    {
                        byte[] imgBytes = (byte[])reader["bImage"];
                        using (MemoryStream ms = new MemoryStream(imgBytes))
                        {
                            pbBookImage.Image = Image.FromStream(ms);
                        }
                    }
                    else
                    {
                        pbBookImage.Image = null; // No image available
                    }
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading image: " + ex.Message);
            }
            finally
            {
                if (connection.State == System.Data.ConnectionState.Open)
                {
                    connection.Close();
                }
            }
        }
    }
}
