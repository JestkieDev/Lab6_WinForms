using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab6_WinForms
{
    public partial class ArrayForm : Form
    {
        private ArrayUtils utils;

        public ArrayForm()
        {
            InitializeComponent();

            btnCreate.Click += BtnCreate_Click;
            btnSort.Click += BtnSort_Click;
            btnStats.Click += BtnStats_Click;

            dataGridView1.CellValidating += DataGridView1_CellValidating;
        }

        // создаем массив
        private void BtnCreate_Click(object sender, EventArgs e)
        {
            int size;

            // проверка ввода размера массива
            if (!int.TryParse(txtSize.Text, out size) || size <= 0)
            {
                MessageBox.Show("Введите корректный положительный размер массива!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSize.Focus();
                return;
            }

            utils = new ArrayUtils(size);
            ShowArray();
        }

        // отображение
        private void ShowArray()
        {
            if (utils == null || utils.Array == null || utils.Array.Length == 0)
                return;

            dataGridView1.Rows.Clear();

            foreach (int x in utils.Array)
                dataGridView1.Rows.Add(new object[] { x });

            foreach (DataGridViewRow row in dataGridView1.Rows)
                row.DefaultCellStyle.BackColor = Color.White;

            lblInfo.Text = "";
        }

        // проверка ручного ввода элемента массива
        private void DataGridView1_CellValidating(object sender, DataGridViewCellValidatingEventArgs e)
        {
            if (e.ColumnIndex == 0) 
            {
                string value = e.FormattedValue?.ToString() ?? "";

                if (!int.TryParse(value, out _))
                {
                    e.Cancel = true; 
                    MessageBox.Show("Можно вводить только целые числа!", "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        // сортировка
        private void BtnSort_Click(object sender, EventArgs e)
        {
            if (utils == null || utils.Array == null || utils.Array.Length == 0)
                return;

            // считываем вручную введенные значения
            for (int i = 0; i < utils.Array.Length; i++)
            {
                if (int.TryParse(dataGridView1.Rows[i].Cells[0].Value?.ToString(), out int val))
                    utils.Array[i] = val;
            }

            // выполняем сортировки и замеряем время
            var (gnomeSorted, gnomeTime) = utils.GnomeSort();
            var (shellSorted, shellTime) = utils.ShellSort();

            // отображаем сортированный массив и время сортировок
            dataGridView1.Rows.Clear();
            foreach (int x in gnomeSorted)
                dataGridView1.Rows.Add(new object[] { x });

            lblInfo.Text = $"GnomeSort: {gnomeTime} ms, ShellSort: {shellTime} ms";
        }

        // статистика(авг, макс, мин)
        private void BtnStats_Click(object sender, EventArgs e)
        {
            if (utils == null || utils.Array == null || utils.Array.Length == 0)
                return;

            for (int i = 0; i < utils.Array.Length; i++)
            {
                if (int.TryParse(dataGridView1.Rows[i].Cells[0].Value?.ToString(), out int val))
                    utils.Array[i] = val;
            }

            int max = utils.Max();
            int min = utils.Min();
            double avg = utils.Average();

            lblInfo.Text = $"Max: {max}, Min: {min}, Avg: {avg:F2}";

            foreach (DataGridViewRow row in dataGridView1.Rows)
            {
                if (int.TryParse(row.Cells[0].Value?.ToString(), out int v))
                {
                    if (v == max) row.DefaultCellStyle.BackColor = Color.Red;
                    else if (v == min) row.DefaultCellStyle.BackColor = Color.LightBlue;
                    else row.DefaultCellStyle.BackColor = Color.White;
                }
            }
        }
    }
}
