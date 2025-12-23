using System;
using System.Windows.Forms;

namespace Lab6_WinForms
{
    public partial class GuessForm : Form
    {
        private double correctAnswer;
        private int attemptsLeft;

        public GuessForm()
        {
            InitializeComponent();
        }

        // начало угадайки

        private void btnStart_Click(object sender, EventArgs e)
        {
            if (!double.TryParse(txtA.Text, out double a) ||
                !double.TryParse(txtB.Text, out double b))
            {
                MessageBox.Show("Введите корректные значения a и b");
                return;
            }

            correctAnswer = Math.Round(NumGuess.Calculate(a, b), 2);
            attemptsLeft = (int)numAttempts.Value;

            lblAttempts.Text = $"Осталось попыток: {attemptsLeft}";
            lblFormula.Text = "f(a,b) = sin((a³ + b⁵)/(2π) · π/180) + ³√(cos(a+b))";

            txtAnswer.Enabled = true;
            btnCheck.Enabled = true;
        }

        // проверка ответа

        private void btnCheck_Click(object sender, EventArgs e)
        {
            if (attemptsLeft <= 0) return;

            if (!double.TryParse(txtAnswer.Text, out double userAnswer))
            {
                MessageBox.Show("Введите корректный ответ");
                return;
            }

            userAnswer = Math.Round(userAnswer, 2);
            attemptsLeft--;

            if (userAnswer == correctAnswer)
            {
                MessageBox.Show("Правильно");
                btnCheck.Enabled = false;
            }
            else
            {
                if (attemptsLeft == 0)
                {
                    MessageBox.Show($"Вы проиграли\nПравильный ответ: {correctAnswer}");
                    btnCheck.Enabled = false;
                }
            }

            lblAttempts.Text = $"Осталось попыток: {attemptsLeft}";
        }

        private void numAttempts_ValueChanged(object sender, EventArgs e)
        {

        }
    }
}
