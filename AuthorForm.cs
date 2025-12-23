using System.Windows.Forms;

namespace Lab6_WinForms
{
    public partial class AuthorForm : Form
    {
        public AuthorForm()
        {
            InitializeComponent();
            lblAuthor.Text =
                "ФИО: Елизаров Максим Александрович\n" +
                "Группа: 6103-090301D\n";
        }
    }
}
