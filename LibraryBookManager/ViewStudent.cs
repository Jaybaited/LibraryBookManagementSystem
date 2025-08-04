using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace LibraryBookManager
{
    public partial class ViewStudent : Form
    {
        private string connectionString = "datasource=localhost;port=3306;username=root;database=db_library;password=";
        private int selectedID = -1;

        public ViewStudent()
        {
            InitializeComponent();
        }

        private void LoadData(string studentIDFilter = "")
        {
            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = string.IsNullOrWhiteSpace(studentIDFilter) ? "SELECT * FROM studentinfo" : "SELECT * FROM studentinfo WHERE StudentID = @studentID";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        if (!string.IsNullOrWhiteSpace(studentIDFilter))
                        {
                            cmd.Parameters.AddWithValue("@studentID", studentIDFilter);
                        }

                        MySqlDataAdapter adapter = new MySqlDataAdapter(cmd);
                        DataTable dt = new DataTable();
                        adapter.Fill(dt);
                        dataGridView1.DataSource = dt;

                        if (!string.IsNullOrWhiteSpace(studentIDFilter) && dt.Rows.Count == 1)
                        {
                            DataRow row = dt.Rows[0];
                            selectedID = Convert.ToInt32(row["id"]);

                            txtStudentName.Text = row["StudentName"].ToString();
                            txtStudentID.Text = row["StudentID"].ToString();
                            txtStudentCourse.Text = row["StudentCourse"].ToString();
                            txtStudentYear.Text = row["StudentYear"].ToString();
                            txtStudentEmail.Text = row["StudentEmail"].ToString();
                            txtStudentContact.Text = row["StudentContact"].ToString();
                            txtDisplay.Text = row["StudentID"].ToString();
                        }
                        else
                        {
                            ClearTextFields();
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error loading data: " + ex.Message);
                }
            }
        }

        private void ClearTextFields()
        {
            selectedID = -1;
            txtStudentName.Clear();
            txtStudentID.Clear();
            txtStudentCourse.Clear();
            txtStudentYear.Clear();
            txtStudentEmail.Clear();
            txtStudentContact.Clear();
            txtDisplay.Clear();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            string filterID = txtDisplay.Text.Trim();
            LoadData(filterID);
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentID.Text))
            {
                MessageBox.Show("Please select a record first or provide a valid Student ID.");
                return;
            }

            using (MySqlConnection conn = new MySqlConnection(connectionString))
            {
                try
                {
                    conn.Open();
                    string query = "UPDATE studentinfo SET StudentName=@name, StudentCourse=@course, StudentYear=@year, StudentEmail=@email, StudentContact=@contact WHERE StudentID=@studentid";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@name", txtStudentName.Text.Trim());
                        cmd.Parameters.AddWithValue("@studentid", txtStudentID.Text.Trim());
                        cmd.Parameters.AddWithValue("@course", txtStudentCourse.Text.Trim());
                        cmd.Parameters.AddWithValue("@year", txtStudentYear.Text.Trim());
                        cmd.Parameters.AddWithValue("@email", txtStudentEmail.Text.Trim());
                        cmd.Parameters.AddWithValue("@contact", txtStudentContact.Text.Trim());

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Record updated successfully!");
                            LoadData();
                        }
                        else
                        {
                            MessageBox.Show("No record was updated. Please check the Student ID or selected record.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error updating record: " + ex.Message);
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtStudentID.Text))
            {
                MessageBox.Show("Please select a record first or provide a valid Student ID.");
                return;
            }

            DialogResult dr = MessageBox.Show("Are you sure you want to delete this record?", "Delete Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (dr == DialogResult.Yes)
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    try
                    {
                        conn.Open();
                        string query = "DELETE FROM studentinfo WHERE StudentID=@studentid";

                        using (MySqlCommand cmd = new MySqlCommand(query, conn))
                        {
                            cmd.Parameters.AddWithValue("@studentid", txtStudentID.Text.Trim());
                            int rowsAffected = cmd.ExecuteNonQuery();
                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Record deleted successfully!");
                                LoadData();
                                ClearTextFields();
                            }
                            else
                            {
                                MessageBox.Show("No record was deleted. Please check the Student ID or selected record.");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Error deleting record: " + ex.Message);
                    }
                }
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            ClearTextFields();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && dataGridView1.Rows[e.RowIndex].Cells["StudentID"].Value != null)
            {
                if (dataGridView1.Columns.Contains("id"))
                {
                    selectedID = Convert.ToInt32(dataGridView1.Rows[e.RowIndex].Cells["id"].Value);
                }

                txtStudentName.Text = dataGridView1.Rows[e.RowIndex].Cells["StudentName"].Value.ToString();
                txtStudentID.Text = dataGridView1.Rows[e.RowIndex].Cells["StudentID"].Value.ToString();
                txtStudentCourse.Text = dataGridView1.Rows[e.RowIndex].Cells["StudentCourse"].Value.ToString();
                txtStudentYear.Text = dataGridView1.Rows[e.RowIndex].Cells["StudentYear"].Value.ToString();
                txtStudentEmail.Text = dataGridView1.Rows[e.RowIndex].Cells["StudentEmail"].Value.ToString();
                txtStudentContact.Text = dataGridView1.Rows[e.RowIndex].Cells["StudentContact"].Value.ToString();
                txtDisplay.Text = dataGridView1.Rows[e.RowIndex].Cells["StudentID"].Value.ToString();
            }
        }
    }
}