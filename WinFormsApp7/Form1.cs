using System;
using System.ComponentModel;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp7
{
    public partial class Form1 : Form
    {
        // Для калькулятора
        private double? firstOperand = null;
        private string currentOperation = null;
        private bool isResultShown = false;

        // Для таймера
        private System.Windows.Forms.Timer countdownTimer;
        private TimeSpan remainingTime;
        private TimeSpan initialTime;
        private bool isTimerRunning = false;

        public Form1()
        {
            InitializeComponent();
            InitializeTimer();
        }

        private void InitializeTimer()
        {
            countdownTimer = new System.Windows.Forms.Timer();
            countdownTimer.Interval = 100; // обновление каждые 100 мс для отображения сотых
            countdownTimer.Tick += CountdownTimer_Tick;
        }

        // Обработчики калькулятора
        private void ButtonDigit_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            if (btn == null) return;
            if (isResultShown)
            {
                // Если только что показан результат, начинаем ввод заново
                textBoxDisplay.Clear();
                isResultShown = false;
            }
            textBoxDisplay.Text += btn.Text;
        }

        private void ButtonOperator_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBoxDisplay.Text))
                return;

            // Сохраняем первое число
            if (double.TryParse(textBoxDisplay.Text, out double num))
            {
                firstOperand = num;
                currentOperation = (sender as Button).Text;
                textBoxDisplay.Clear();
                isResultShown = false;
            }
            else
            {
                MessageBox.Show("Введите корректное число", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void ButtonEquals_Click(object sender, EventArgs e)
        {
            if (!firstOperand.HasValue || string.IsNullOrWhiteSpace(textBoxDisplay.Text))
            {
                MessageBox.Show("Введите оба операнда", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(textBoxDisplay.Text, out double secondOperand))
            {
                MessageBox.Show("Введите корректное число", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double result = 0;
            bool error = false;

            switch (currentOperation)
            {
                case "+":
                    result = firstOperand.Value + secondOperand;
                    break;
                case "-":
                    result = firstOperand.Value - secondOperand;
                    break;
                case "*":
                    result = firstOperand.Value * secondOperand;
                    break;
                case "/":
                    if (secondOperand == 0)
                    {
                        MessageBox.Show("Деление на ноль невозможно", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        error = true;
                        break;
                    }
                    result = firstOperand.Value / secondOperand;
                    break;
                default:
                    error = true;
                    break;
            }

            if (!error)
            {
                textBoxDisplay.Text = result.ToString();
                isResultShown = true;
                // Сохраняем результат? Можно добавить в историю, но пока просто отображаем.
                // Для сохранения можно записать в переменную или список.
                // Сбросим firstOperand, чтобы начать новое вычисление
                firstOperand = null;
                currentOperation = null;
            }
            else
            {
                // Если ошибка, оставляем как есть
                firstOperand = null;
                currentOperation = null;
            }
        }

        private void ButtonClear_Click(object sender, EventArgs e)
        {
            textBoxDisplay.Clear();
            firstOperand = null;
            currentOperation = null;
            isResultShown = false;
        }

        // Обработчики таймера
        private void ButtonStartTimer_Click(object sender, EventArgs e)
        {
            if (isTimerRunning)
                return;

            // Парсим введенное время
            if (!ParseTime(textBoxTimerInput.Text, out TimeSpan time))
            {
                MessageBox.Show("Введите время в формате ЧЧ:ММ:СС:ММ (например, 00:05:30:00)", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (time.TotalMilliseconds <= 0)
            {
                MessageBox.Show("Время должно быть больше нуля", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            initialTime = time;
            remainingTime = time;
            UpdateTimerDisplay();
            textBoxTimerInput.ReadOnly = true;
            buttonStartTimer.Enabled = false;
            buttonStopTimer.Enabled = true;
            buttonResetTimer.Enabled = true;
            isTimerRunning = true;
            countdownTimer.Start();
        }

        private void ButtonStopTimer_Click(object sender, EventArgs e)
        {
            if (isTimerRunning)
            {
                countdownTimer.Stop();
                isTimerRunning = false;
                buttonStartTimer.Enabled = true;
                buttonStartTimer.Text = "Продолжить";
                buttonStopTimer.Enabled = false;
            }
        }

        private void ButtonResetTimer_Click(object sender, EventArgs e)
        {
            countdownTimer.Stop();
            isTimerRunning = false;
            remainingTime = initialTime; // сброс до начального
            UpdateTimerDisplay();
            textBoxTimerInput.ReadOnly = false;
            buttonStartTimer.Enabled = true;
            buttonStartTimer.Text = "Старт";
            buttonStopTimer.Enabled = false;
            buttonResetTimer.Enabled = false;
        }

        private void CountdownTimer_Tick(object sender, EventArgs e)
        {
            if (remainingTime.TotalMilliseconds <= 0)
            {
                countdownTimer.Stop();
                isTimerRunning = false;
                textBoxTimerInput.ReadOnly = false;
                buttonStartTimer.Enabled = true;
                buttonStartTimer.Text = "Старт";
                buttonStopTimer.Enabled = false;
                buttonResetTimer.Enabled = false;
                MessageBox.Show("Время вышло!", "Таймер", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            remainingTime = remainingTime.Subtract(TimeSpan.FromMilliseconds(100));
            UpdateTimerDisplay();
        }

        private bool ParseTime(string input, out TimeSpan time)
        {
            time = TimeSpan.Zero;
            // Ожидаем формат ЧЧ:ММ:СС:ММ (ММ - сотые, две цифры)
            string[] parts = input.Split(':');
            if (parts.Length != 4)
                return false;

            if (!int.TryParse(parts[0], out int hours) || hours < 0)
                return false;
            if (!int.TryParse(parts[1], out int minutes) || minutes < 0 || minutes >= 60)
                return false;
            if (!int.TryParse(parts[2], out int seconds) || seconds < 0 || seconds >= 60)
                return false;
            if (!int.TryParse(parts[3], out int centiseconds) || centiseconds < 0 || centiseconds >= 100)
                return false;

            time = new TimeSpan(0, hours, minutes, seconds, centiseconds * 10); // умножаем на 10, чтобы получить миллисекунды (сотые * 10 = мс)
            return true;
        }

        private void UpdateTimerDisplay()
        {
            // Форматируем в ЧЧ:ММ:СС:ММ
            int hours = remainingTime.Hours;
            int minutes = remainingTime.Minutes;
            int seconds = remainingTime.Seconds;
            int centiseconds = remainingTime.Milliseconds / 10;
            labelTimerDisplay.Text = $"{hours:D2}:{minutes:D2}:{seconds:D2}:{centiseconds:D2}";
        }

        // Дополнительно: обработка ввода только цифр для калькулятора
        private void textBoxDisplay_KeyPress(object sender, KeyPressEventArgs e)
        {
            // разрешаем цифры, запятую, Backspace
            if (!char.IsDigit(e.KeyChar) && e.KeyChar != ',' && e.KeyChar != (char)Keys.Back)
                e.Handled = true;
        }
    }
}