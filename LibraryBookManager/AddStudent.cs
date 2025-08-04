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
    public partial class AddStudent : Form
    {

        string connectionString = "server=localhost;port=3306;username=root;password=;database=db_library;";

        public AddStudent()
        {
            InitializeComponent();
        }

        private void AddStudent_Load(object sender, EventArgs e)
        {

        }

        private void btnCancel_Click(object sender, EventArgs e)
        {

            this.Close();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {

            txtStudentName.Clear();
            txtStudentID.Clear();
            txtStudentCourse.Clear();
            txtStudentYear.Clear();
            txtStudentEmail.Clear();
            txtStudentContact.Clear();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentName.Text) ||
                string.IsNullOrWhiteSpace(txtStudentID.Text) ||
                string.IsNullOrWhiteSpace(txtStudentCourse.Text) ||
                string.IsNullOrWhiteSpace(txtStudentYear.Text) ||
                string.IsNullOrWhiteSpace(txtStudentEmail.Text) ||
                string.IsNullOrWhiteSpace(txtStudentContact.Text))
            {
                MessageBox.Show("Please fill in all fields before saving.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();


                    string query = "INSERT INTO studentInfo " +
                                   "(StudentName, StudentID, StudentCourse, StudentYear, StudentEmail, StudentContact) " +
                                   "VALUES (@StudentName, @StudentID, @StudentCourse, @StudentYear, @StudentEmail, @StudentContact)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {

                        cmd.Parameters.AddWithValue("@StudentName", txtStudentName.Text);
                        cmd.Parameters.AddWithValue("@StudentID", txtStudentID.Text);
                        cmd.Parameters.AddWithValue("@StudentCourse", txtStudentCourse.Text);
                        cmd.Parameters.AddWithValue("@StudentYear", txtStudentYear.Text);
                        cmd.Parameters.AddWithValue("@StudentEmail", txtStudentEmail.Text);
                        cmd.Parameters.AddWithValue("@StudentContact", txtStudentContact.Text);

                        cmd.ExecuteNonQuery();
                    }

                    conn.Close();
                }


                MessageBox.Show("Record saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtStudentName.Clear();
                txtStudentID.Clear();
                txtStudentCourse.Clear();
                txtStudentYear.Clear();
                txtStudentEmail.Clear();
                txtStudentContact.Clear();
            }
            catch (Exception ex)
            {

                MessageBox.Show("Error saving record: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
