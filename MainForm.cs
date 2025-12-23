using System;
using System.Windows.Forms;

namespace Lab6_WinForms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnGuess_Click(object sender, EventArgs e)
        {
            new GuessForm().ShowDialog();
        }

        private void btnArray_Click(object sender, EventArgs e)
        {
            new ArrayForm().ShowDialog();
        }

        private void btnSnake_Click(object sender, EventArgs e)
        {
            new SnakeForm().ShowDialog();
        }

        private void btnAuthor_Click(object sender, EventArgs e)
        {
            new AuthorForm().ShowDialog();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            DialogResult res = MessageBox.Show(
                "Вы уверены, что хотите выйти?",
                "Выход",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (res == DialogResult.No)
                e.Cancel = true;
        }
    }
}
