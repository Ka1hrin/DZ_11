using System;

namespace Laba13.BankAccounts
{
    public class BankTransaction
    {
        public decimal Amount { get; }
        public DateTime Created {  get; }

        public BankTransaction(decimal amount)
        {
            Amount = amount;
            Created = DateTime.Now;
        }

        public void PrintInfo()
        {
            Console.WriteLine($"Дата пополнения: {Created}, сумма пополнения: {Amount}");
        }
    }
}

