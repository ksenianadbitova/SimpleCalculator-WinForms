using System;
using System.Windows.Forms;

namespace SimpleCalculator
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        // Обработчик кнопки "+"
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (TryParseNumbers(out double num1, out double num2))
            {
                double result = num1 + num2;
                lblResult.Text = $"Результат: {result}";
            }
        }

        // Обработчик кнопки "-"
        private void btnSubtract_Click(object sender, EventArgs e)
        {
            if (TryParseNumbers(out double num1, out double num2))
            {
                double result = num1 - num2;
                lblResult.Text = $"Результат: {result}";
            }
        }

        // Обработчик кнопки "Очистить"
        private void btnClear_Click(object sender, EventArgs e)
        {
            txtFirstNumber.Clear();
            txtSecondNumber.Clear();
            lblResult.Text = "Результат: 0";
        }

        // Вспомогательный метод для парсинга и валидации
        private bool TryParseNumbers(out double num1, out double num2)
        {
            num1 = 0;
            num2 = 0;

            if (!double.TryParse(txtFirstNumber.Text, out num1) ||
                !double.TryParse(txtSecondNumber.Text, out num2))
            {
                MessageBox.Show("Введите корректные числа!", "Ошибка",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        // Обработчик кнопки "*"
        private void btnMultiply_Click(object sender, EventArgs e)
        {
            if (TryParseNumbers(out double num1, out double num2))
            {
                double result = num1 * num2;
                lblResult.Text = $"Результат: {result}";
            }
        }

        // Обработчик кнопки "/"
        private void btnDivide_Click(object sender, EventArgs e)
        {
            if (TryParseNumbers(out double num1, out double num2))
            {
                if (num2 != 0)
                {
                    double result = num1 / num2;
                    lblResult.Text = $"Результат: {result}";
                }
                else
                {
                    MessageBox.Show("Ошибка деления на ноль.", "Ошибка",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}