using System;
using System.Collections;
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
using System.IO; 

namespace LibraryBookManager
{
    public partial class AddBooks : Form
    {
        MySqlConnection connection = new MySqlConnection("datasource=localhost;port=3306;username=root;database=db_library;password=");

        public AddBooks()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            string bname = txtBookName.Text;
            string bauthor = txtAuthor.Text;
            string publication = txtPublication.Text;
            string pdate = dateTimePicker1.Text;

            

            if (!Int64.TryParse(txtPrice.Text, out Int64 price) || !Int64.TryParse(txtQuantity.Text, out Int64 quan))
            {
                MessageBox.Show("Invalid numeric input for Price or Quantity.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtBookName.Text) ||
                string.IsNullOrWhiteSpace(txtAuthor.Text) ||
                string.IsNullOrWhiteSpace(txtPublication.Text) ||
                string.IsNullOrWhiteSpace(dateTimePicker1.Text) ||
                string.IsNullOrWhiteSpace(txtPrice.Text) ||
                string.IsNullOrWhiteSpace(txtQuantity.Text))
            {
                MessageBox.Show("All fields must be filled!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            byte[] imageBytes = null;
            if (pbBookImage.Image != null)
            {
                using (MemoryStream ms = new MemoryStream())
                {
                    pbBookImage.Image.Save(ms, pbBookImage.Image.RawFormat);
                    imageBytes = ms.ToArray();
                }
            }

            try
            {
                connection.Open();
                string query = "INSERT INTO newbook (`bName`, `bAuthor`, `bPubl`, `bDate`, `bPrice`, `bQuan`, `bImage`) VALUES (@bname, @bauthor, @publication, @pdate, @price, @quan, @image)";

                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@bname", bname);
                    cmd.Parameters.AddWithValue("@bauthor", bauthor);
                    cmd.Parameters.AddWithValue("@publication", publication);
                    cmd.Parameters.AddWithValue("@pdate", pdate);
                    cmd.Parameters.AddWithValue("@price", price);
                    cmd.Parameters.AddWithValue("@quan", quan);

                    if (imageBytes != null)
                    {
                        cmd.Parameters.AddWithValue("@image", imageBytes);
                    }
                    else
                    {
                        cmd.Parameters.AddWithValue("@image", DBNull.Value);
                    }

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Data saved successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtBookName.Clear();
                txtAuthor.Clear();
                txtPublication.Clear();
                txtPrice.Clear();
                txtQuantity.Clear();
                dateTimePicker1.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Database Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                connection.Close();
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("This will delete any unsaved data.", "Are you sure?", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning) == DialogResult.OK)
            {
                this.Close();
            }
        }

        private void txtBookName_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
               
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.gif;*.bmp";

                
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    
                    pbBookImage.Image = Image.FromFile(ofd.FileName);
                }
            }
        }
    }
}
