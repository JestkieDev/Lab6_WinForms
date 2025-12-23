using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace Lab6_WinForms
{
    public partial class SnakeForm : Form
    {
        private const int ROWS = 20;
        private const int COLS = 20;

        private LinkedList<Point> snake;
        private Point food;

        private int dx = 1;
        private int dy = 0;

        private Timer timer;
        private Random rnd = new Random();
        private bool gameOver;

        public SnakeForm()
        {
            InitializeComponent();

            InitGrid();
            StartGame();

            timer = new Timer();
            timer.Interval = 200;
            timer.Tick += GameTick;
            timer.Start();

            KeyPreview = true;
            KeyDown += SnakeForm_KeyDown;
            FormClosing += SnakeForm_FormClosing;
        }

        // Инициализируем поле

        private void InitGrid()
        {
            dataGridView1.RowCount = ROWS;
            dataGridView1.ColumnCount = COLS;

            foreach (DataGridViewColumn c in dataGridView1.Columns)
                c.Width = 20;

            foreach (DataGridViewRow r in dataGridView1.Rows)
                r.Height = 20;

            dataGridView1.ClearSelection();
            dataGridView1.Enabled = false;
        }

        private void StartGame()
        {
            gameOver = false;
            snake = new LinkedList<Point>();

            int x = COLS / 2;
            int y = ROWS / 2;

            snake.AddLast(new Point(x, y));
            SpawnFood();
            Draw();
        }

        // Игровая логика

        private void GameTick(object sender, EventArgs e)
        {
            if (gameOver) return;

            Point head = snake.Last.Value;
            Point newHead = new Point(head.X + dx, head.Y + dy);

            // Стена
            if (newHead.X < 0 || newHead.X >= COLS ||
                newHead.Y < 0 || newHead.Y >= ROWS)
            {
                EndGame();
                return;
            }

            // Об себя
            if (snake.Contains(newHead))
            {
                EndGame();
                return;
            }

            snake.AddLast(newHead);

            if (newHead == food)
            {
                SpawnFood(); // Если едим - растем
            }
            else
            {
                snake.RemoveFirst(); // Если нет - убираем, возвращаемся к текущему размеру
            }

            Draw();
        }

        // Спавн еды

        private void SpawnFood()
        {
            Point p;
            do
            {
                p = new Point(rnd.Next(COLS), rnd.Next(ROWS));
            }
            while (snake.Contains(p));

            food = p;
        }

        // Отрисовка змейки

        private void Draw()
        {
            for (int r = 0; r < ROWS; r++)
                for (int c = 0; c < COLS; c++)
                    dataGridView1.Rows[r].Cells[c].Style.BackColor = Color.White;

            foreach (Point p in snake)
                dataGridView1.Rows[p.Y].Cells[p.X].Style.BackColor = Color.Green;

            dataGridView1.Rows[food.Y].Cells[food.X].Style.BackColor = Color.Red;
        }

        // Конец игры

        private void EndGame()
        {
            gameOver = true;
            timer.Stop();

            var res = MessageBox.Show(
                "Вы проиграли 😢\nСыграть ещё раз?",
                "Snake",
                MessageBoxButtons.YesNo);

            if (res == DialogResult.Yes)
            {
                StartGame();
                timer.Start();
            }
            else
            {
                Close();
            }
        }

        // Управление (стрелки)

        private void SnakeForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Up && dy != 1) { dx = 0; dy = -1; }
            if (e.KeyCode == Keys.Down && dy != -1) { dx = 0; dy = 1; }
            if (e.KeyCode == Keys.Left && dx != 1) { dx = -1; dy = 0; }
            if (e.KeyCode == Keys.Right && dx != -1) { dx = 1; dy = 0; }
        }

        // Закрытие формы змейки

        private void SnakeForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            timer.Stop();
            timer.Dispose();
        }
    }
}
