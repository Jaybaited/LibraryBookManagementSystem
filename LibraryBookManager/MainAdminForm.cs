using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LibraryBookManager
{
    public partial class MainAdminForm : Form
    {
        private Form activeForm = null;

        public MainAdminForm()
        {
            InitializeComponent();
        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void OpenForm(Form form)
        {
            if (activeForm != null)
            {
                activeForm.Close();
            }
            activeForm = form;
            form.Show();
        }

        private void viewStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new ViewStudent());
        }

        private void MainAdminForm_Load(object sender, EventArgs e)
        {

        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {

            DialogResult result = MessageBox.Show("Are you sure you want to exit?", "   ", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                this.Hide();
                LoginForm Login = new LoginForm();
                Login.Show();
            }
        }

        private void booksToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void addNewBook_Click(object sender, EventArgs e)
        {
            OpenForm(new AddBooks());
        }

        private void viewBooksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new ViewBook());
        }

        private void addStudentToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new AddStudent());
        }

        private void issueBooksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new IssueBook());
        }

        private void studentToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void studentToolStripMenuItem_Click_1(object sender, EventArgs e)
        {

        }

        private void returnBooksToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new ReturnBook());
        }

        private void completeBookDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new BookDetails());
        }

        private void adminToolStripMenuItem_Click(object sender, EventArgs e)
        {
           
        }

        private void addRolesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new AddRole());
        }

        private void userListToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new UserList());
        }

        private void borrowRequestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new BorrowRequest());
        }
    }
}
