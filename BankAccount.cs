using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
[assembly: System.Runtime.CompilerServices.InternalsVisibleTo("TestBankAccount")]

namespace Laba13.BankAccounts
{
    public class BankAccount
    {
        private static int _bankId = 0;
        public int BankNumber { get; }
        private string? _holder; 
        private decimal _balance;
        public TypesOfAccount Account { get; set; }
        public readonly Queue<BankTransaction> _transactions;

        #region Конструкторы 
        internal BankAccount()
        {
            Holder = "Неизвестно";
            BankNumber = BankId();
            Balance = 0;
            Account = TypesOfAccount.Current;
            _transactions = new Queue<BankTransaction>();
        }

        internal BankAccount(string name, decimal balance)
        {
            Holder = name;
            BankNumber = BankId();
            Balance = balance;
            Account = TypesOfAccount.Current;
            _transactions = new Queue<BankTransaction>();
        }

        internal BankAccount(string name, TypesOfAccount account)
        {
            Holder = name;
            BankNumber = BankId();
            Balance = 0;
            Account = account;
            _transactions = new Queue<BankTransaction>();
        }

        internal BankAccount(string name, decimal balance, TypesOfAccount account)
        {
            Holder = name;
            BankNumber = BankId();
            Balance = balance;
            Account = account;
            _transactions = new Queue<BankTransaction>();
        }
        #endregion
        #region Свойства 
        public string? Holder
        {
            get { return _holder; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    throw new ArgumentException("Имя держателя не может быть пустым!");
                _holder = value;
            }
        }

        public decimal Balance
        {
            get { return _balance; }
            private set
            {
                if (value < 0)
                    throw new ArgumentException("Баланс не может быть отрицательным!");
                _balance = value;
            }
        }
        #endregion

        /// <summary>
        /// Индексатор для получения транзакции по её порядковому номеру
        /// </summary>
        public BankTransaction this[int number]
        {
            get
            {
                int index = number - 1;

                if (index < 0 || index >= _transactions.Count)
                    throw new ArgumentOutOfRangeException("Неверный индекс транзакции!");

                return _transactions.ToArray()[index];
            }
        }

        [Conditional("DEBUG_ACCOUNT")]
        public void DumpToScreen() 
        {
            Console.WriteLine($"Номер счета: {BankNumber}\nДержатель: {Holder}\nТип счета: {BankHelp.EnumName(Account)}\n" +
                $"Текущий баланс: {Balance}\nКоличество транзакций: {_transactions.Count}");

            for(int i = 1; i <= _transactions.Count; i++)
            {
                BankTransaction account = this[i];
                account.PrintInfo();
            }
        }
        #region Методы из прошлых номеров 
        /// <summary>
        /// Перевод денег с чужого счета на текущий
        /// </summary>
        public void Transfer(BankAccount bankAccount, decimal money)
        {
            if (bankAccount == this)
                throw new ArgumentException("Вы не можете перевести деньги на этот же счет!");
            if (bankAccount == null)
                throw new ArgumentNullException(nameof(bankAccount), "Счет не может быть пустым!");

            bankAccount.Withdraw(money);
            this.Deposit(money);

            Console.WriteLine($"Перевод {money} руб. выполнен успешно!");
        }

        private static int BankId()
        {
            return ++_bankId;
        }

        /// <summary>
        /// Снять деньги со счета
        /// </summary>
        public decimal Withdraw(decimal value)
        {
            if (value > _balance)
                throw new ArgumentException("На счете недостаточно средств");
            if (value <= 0)
                throw new ArgumentException("Число не может быть отрицательным!");

            _balance -= value;
            BankTransaction bankTransaction = new BankTransaction(-value);
            _transactions.Enqueue(bankTransaction);

            return _balance;
        }

        /// <summary>
        /// Пополнить счет
        /// </summary>
        public decimal Deposit(decimal value)
        {
            if (value <= 0)
                throw new ArgumentException("Число не может быть отрицательным!");

            _balance += value;
            BankTransaction bankTransaction = new BankTransaction(value);
            _transactions.Enqueue(bankTransaction);

            return _balance;
        }

        /// <summary>
        /// Записать транзакцию в файл
        /// </summary>
        public void Dispose()
        {
            GC.SuppressFinalize(this);

            using (StreamWriter file = new StreamWriter("Transactions.txt", true))
            {
                while (_transactions.Count > 0)
                {
                    BankTransaction item = _transactions.Dequeue();
                    file.WriteLine($"Номер счета: {BankNumber}, Дата: {item.Created}, Сумма: {item.Amount}");
                }
            }

            Console.WriteLine($"История транзакций счета {BankNumber} сохранена в файл Transactions.txt");
        }
        
        public void PrintInfo()
        {
            Console.WriteLine($"Номер счета: {BankNumber}, тип счета: {BankHelp.EnumName(Account)}, баланс: {_balance}\n");
        }
    }

    internal static class BankHelp
    {
        public static string EnumName(TypesOfAccount account)
        {
            return account switch
            {
                TypesOfAccount.Current => "Текущий счет",
                TypesOfAccount.Savings => "Накопительный счет",
                _ => "Неизвестный тип счета!"
            };
        }
    }
    #endregion
}