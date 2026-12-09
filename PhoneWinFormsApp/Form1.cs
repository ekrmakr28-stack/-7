using System;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace PhoneWinFormsApp
{
    public partial class Form1 : Form
    {
        private Phone myPhone;

        // Элементы интерфейса
        private Label lblTitle, lblState, lblStateVal, lblBalance, lblBalanceVal, lblAmount;
        private TextBox txtAmount;
        private Button btnCall, btnAnswer, btnEnd, btnCheck, btnRecharge;

        public Form1()
        {
            // Настройка окна
            this.Text = "Телефон (Паттерн Состояние)";
            this.Size = new Size(500, 400);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.FormBorderStyle = FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;

            // Создаем телефон: номер, баланс 100р, вероятность звонка 30%
            myPhone = new Phone("+79001234567", 100.0, 0.3);

            // Рисуем интерфейс
            CreateUI();
            
            // Обновляем текст на форме
            UpdateUI();
        }

        private void CreateUI()
        {
            // Заголовок
            lblTitle = new Label 
            { 
                Text = "Управление телефоном", 
                Font = new Font("Segoe UI", 14, FontStyle.Bold), 
                Location = new Point(20, 15), 
                AutoSize = true 
            };

            // Состояние
            lblState = new Label 
            { 
                Text = "Состояние:", 
                Location = new Point(20, 70), 
                AutoSize = true 
            };
            lblStateVal = new Label 
            { 
                Text = "...", 
                Location = new Point(120, 70), 
                AutoSize = true, 
                ForeColor = Color.Blue, 
                Font = new Font("Segoe UI", 10, FontStyle.Bold) 
            };

            // Баланс
            lblBalance = new Label 
            { 
                Text = "Баланс:", 
                Location = new Point(20, 100), 
                AutoSize = true 
            };
            lblBalanceVal = new Label 
            { 
                Text = "...", 
                Location = new Point(120, 100), 
                AutoSize = true, 
                ForeColor = Color.Green, 
                Font = new Font("Segoe UI", 10, FontStyle.Bold) 
            };

            // Поле ввода суммы
            lblAmount = new Label 
            { 
                Text = "Сумма пополнения:", 
                Location = new Point(20, 140), 
                AutoSize = true 
            };
            txtAmount = new TextBox 
            { 
                Location = new Point(200, 137), 
                Width = 100, 
                Text = "10" 
            };

            // Кнопки
            btnCall = new Button 
            { 
                Text = "Позвонить", 
                Location = new Point(20, 190), 
                Width = 140 
            };
            btnAnswer = new Button 
            { 
                Text = "Ответить на звонок", 
                Location = new Point(180, 190), 
                Width = 160 
            };
            btnEnd = new Button 
            { 
                Text = "Завершить разговор", 
                Location = new Point(360, 190), 
                Width = 120 
            };
            
            btnCheck = new Button 
            { 
                Text = "Проверить входящий", 
                Location = new Point(20, 240), 
                Width = 180 
            };
            btnRecharge = new Button 
            { 
                Text = "Пополнить баланс", 
                Location = new Point(220, 240), 
                Width = 160 
            };

            // Привязываем нажатия кнопок к методам
            btnCall.Click += (s, e) => { myPhone.MakeCall(); UpdateUI(); };
            btnAnswer.Click += (s, e) => { myPhone.AnswerCall(); UpdateUI(); };
            btnEnd.Click += (s, e) => { myPhone.EndCall(); UpdateUI(); };
            btnCheck.Click += (s, e) => { myPhone.CheckIncoming(); UpdateUI(); };
            btnRecharge.Click += BtnRecharge_Click;

            // Добавляем всё на форму
            this.Controls.Add(lblTitle);
            this.Controls.Add(lblState);
            this.Controls.Add(lblStateVal);
            this.Controls.Add(lblBalance);
            this.Controls.Add(lblBalanceVal);
            this.Controls.Add(lblAmount);
            this.Controls.Add(txtAmount);
            this.Controls.Add(btnCall);
            this.Controls.Add(btnAnswer);
            this.Controls.Add(btnEnd);
            this.Controls.Add(btnCheck);
            this.Controls.Add(btnRecharge);
        }

        private void BtnRecharge_Click(object sender, EventArgs e)
        {
            // Используем инвариантную культуру для корректного парсинга чисел
            if (double.TryParse(txtAmount.Text, NumberStyles.Any, 
                                CultureInfo.InvariantCulture, 
                                out double amount) && amount > 0)
            {
                myPhone.Recharge(amount);
            }
            else
            {
                MessageBox.Show("Введите число больше 0!", "Ошибка", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            UpdateUI();
        }

        private void UpdateUI()
        {
            // Обновляем текст
            lblStateVal.Text = GetStateName(myPhone.State);
            lblBalanceVal.Text = myPhone.Balance.ToString("F2", CultureInfo.InvariantCulture) + " руб.";

            // Определяем текущее состояние
            bool isIdle = myPhone.State is IdleState;
            bool isRinging = myPhone.State is RingingState;
            bool isInCall = myPhone.State is InCallState;
            bool isBlocked = myPhone.State is BlockedState;

            // Включаем/выключаем кнопки
            btnCall.Enabled = isIdle;
            btnAnswer.Enabled = isRinging;
            btnEnd.Enabled = isRinging || isInCall;
            btnCheck.Enabled = isIdle;
            btnRecharge.Enabled = !isRinging && !isInCall;
            txtAmount.Enabled = !isRinging && !isInCall;
        }

        private string GetStateName(IState state)
        {
            if (state is IdleState) return "Ожидание";
            if (state is RingingState) return "Звонок";
            if (state is InCallState) return "Разговор";
            if (state is BlockedState) return "Заблокирован";
            return "Неизвестно";
        }
    }
}