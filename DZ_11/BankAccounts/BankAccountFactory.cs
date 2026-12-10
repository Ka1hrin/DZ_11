using System;

using System.Collections;

namespace Laba13.BankAccounts
{
    public class BankAccountFactory
    {
        private Hashtable _accounts = new Hashtable();

        #region Создание счета (перегрузка)
        public int CreateAccount()
        {
            return AddAccount(new BankAccount());
        }

        public int CreateAccount(string name, decimal balance)
        {
            return AddAccount(new BankAccount(name, balance));
        }

        public int CreateAccount(string name, TypesOfAccount account)
        {
            return AddAccount(new BankAccount(name, account));
        }

        public int CreateAccount(string name, decimal balance, TypesOfAccount account)
        {
            return AddAccount(new BankAccount(name, balance, account));
        }

        /// <summary>
        /// Кладет счет в хеш-таблицу и возвращает его номер
        /// </summary>
        private int AddAccount(BankAccount bankAccount)
        {
            _accounts.Add(bankAccount.BankNumber, bankAccount);
            return bankAccount.BankNumber;
        }
        #endregion
        #region Закрыть счет 
        public void CloseAccount(int bankNumber)
        {
            if (_accounts.ContainsKey(bankNumber))
            {
                _accounts.Remove(bankNumber);
                Console.WriteLine($"Счет {bankNumber} успешно закрыт.");
            }
            else
            {
                Console.WriteLine($"Счет {bankNumber} не найден!");
            }
        }
        #endregion
        #region Вывести все открытые счета 
        public void PrintInfo()
        {
            Console.WriteLine("Список всех открытых счетов (на данный момент):");
            foreach (DictionaryEntry item in _accounts)
            {
                Console.WriteLine(item.Value);
            }
            Console.WriteLine();
        }
        #endregion
    }
}
