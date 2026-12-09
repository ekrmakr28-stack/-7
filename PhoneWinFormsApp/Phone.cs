using System;

namespace PhoneWinFormsApp
{
    // 1. Интерфейс Состояния (State)
    public interface IState
    {
        void MakeCall(Phone phone);
        void AnswerCall(Phone phone);
        void EndCall(Phone phone);
        void Recharge(Phone phone, double amount);
        void CheckIncoming(Phone phone);
    }

    // 2. Класс Конечный автомат (StateMachine) — Телефон
    public class Phone
    {
        public string Number { get; set; }
        public double Balance { get; set; }
        public double CallProbability { get; set; }
        public IState State { get; set; }

        public Phone(string number, double balance, double probability)
        {
            Number = number;
            Balance = balance;
            CallProbability = probability;
            
            // Начальное состояние
            State = new IdleState();
            if (Balance <= 0)
                State = new BlockedState();
        }

        // Методы делегируют управление текущему состоянию
        public void MakeCall() => State.MakeCall(this);
        public void AnswerCall() => State.AnswerCall(this);
        public void EndCall() => State.EndCall(this);
        public void Recharge(double amount) => State.Recharge(this, amount);
        public void CheckIncoming() => State.CheckIncoming(this);

        public override string ToString()
        {
            return $"[Телефон {Number} | Баланс: {Balance:F2} | Состояние: {State.GetType().Name}]";
        }
    }

    // 3. Конкретное состояние: Ожидание
    public class IdleState : IState
    {
        public void MakeCall(Phone phone)
        {
            if (phone.Balance > 0)
            {
                phone.State = new InCallState();
            }
            else
            {
                phone.State = new BlockedState();
            }
        }

        public void AnswerCall(Phone phone)
        {
            // Нечего отвечать
        }

        public void EndCall(Phone phone)
        {
            // Не разговариваем
        }

        public void Recharge(Phone phone, double amount)
        {
            phone.Balance += amount;
        }

        public void CheckIncoming(Phone phone)
        {
            Random rnd = new Random();
            if (rnd.NextDouble() < phone.CallProbability)
            {
                phone.State = new RingingState();
            }
        }
    }

    // 4. Конкретное состояние: Звонок
    public class RingingState : IState
    {
        public void MakeCall(Phone phone)
        {
            // Нельзя звонить, когда звонят
        }

        public void AnswerCall(Phone phone)
        {
            phone.State = new InCallState();
        }

        public void EndCall(Phone phone)
        {
            phone.State = new IdleState();
        }

        public void Recharge(Phone phone, double amount)
        {
            // Нельзя пополнить во время звонка
        }

        public void CheckIncoming(Phone phone)
        {
            // Уже звонит
        }
    }

    // 5. Конкретное состояние: Разговор
    public class InCallState : IState
    {
        public void MakeCall(Phone phone)
        {
            // Уже говорим
        }

        public void AnswerCall(Phone phone)
        {
            // Уже говорим
        }

        public void EndCall(Phone phone)
        {
            // Списываем 1.5 рубля за разговор
            phone.Balance -= 1.5;
            
            if (phone.Balance > 0)
            {
                phone.State = new IdleState();
            }
            else
            {
                phone.State = new BlockedState();
            }
        }

        public void Recharge(Phone phone, double amount)
        {
            // Нельзя пополнить во время разговора
        }

        public void CheckIncoming(Phone phone)
        {
            // Линия занята
        }
    }

    // 6. Конкретное состояние: Заблокирован
    public class BlockedState : IState
    {
        public void MakeCall(Phone phone)
        {
            // Заблокировано
        }

        public void AnswerCall(Phone phone)
        {
            // Заблокировано
        }

        public void EndCall(Phone phone)
        {
            // Заблокировано
        }

        public void CheckIncoming(Phone phone)
        {
            // Заблокировано
        }

        public void Recharge(Phone phone, double amount)
        {
            phone.Balance += amount;
            if (phone.Balance > 0)
            {
                phone.State = new IdleState();
            }
        }
    }
}