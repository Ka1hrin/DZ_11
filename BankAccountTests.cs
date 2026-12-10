using Laba13.BankAccounts;

namespace TestBankAccount
{
    [TestClass]
    public sealed class BankAccountTests
    {
        [TestMethod]
        public void Test_Holder_ThrowException()
        {
            // 1. Arrange (Подготовка)
            var account = new BankAccount(string.Empty, 100m);

            // 2. Act & Assert 
            Assert.Throws<ArgumentException>(() => account.Holder);
        }

        [TestMethod]
        public void Test_Holder()
        {
            // 1. Arrange (Подготовка)
            var validName = "Иван Иванов";

            // 2. Act & 3. Assert (Действие и проверка)

            // Проверяем конструктор по умолчанию 
            var acc1 = new BankAccount();
            Assert.AreEqual("Неизвестно", acc1.Holder, "Ошибка в конструкторе по умолчанию");

            // Проверяем конструктор с балансом
            var acc2 = new BankAccount(validName, 100m);
            Assert.AreEqual(validName, acc2.Holder, "Ошибка в конструкторе с балансом");

            // Проверяем конструктор с типом счета
            var acc3 = new BankAccount(validName, TypesOfAccount.Current);
            Assert.AreEqual(validName, acc3.Holder, "Ошибка в конструкторе с типом счета");

            // Проверяем полный конструктор
            var acc4 = new BankAccount(validName, 100m, TypesOfAccount.Savings);
            Assert.AreEqual(validName, acc4.Holder, "Ошибка в полном конструкторе");
        }

        [TestMethod]
        public void Test_Balance_ThrowException()
        {
            var isNotValid = -100m;

            Assert.Throws<ArgumentException>(() =>
            {
                var account = new BankAccount("Иван Иванов", isNotValid);
            });
        }

        [TestMethod]
        public void Test_Balance()
        {
            // 1. Arrange (Подготовка)
            var validBalance = 1000m;

            // 2. Act & 3. Assert (Действие и проверка)

            // Проверяем конструктор по умолчанию 
            var acc1 = new BankAccount();
            Assert.AreEqual(0m, acc1.Balance, "Ошибка в конструкторе по умолчанию");

            // Проверяем конструктор с балансом
            var acc2 = new BankAccount("Иван Иванов", validBalance);
            Assert.AreEqual(validBalance, acc2.Balance, "Ошибка в конструкторе с балансом");
        }

        [TestMethod]
        public void Test_Withdraw_ThrowException_IsNotValid()
        {
            // 1. Arrange (Подготовка)
            var acc1 = new BankAccount("Иванов Иван", 1000m);
            var isNotValid = -100m;

            // 2. Act & 3. Assert
            Assert.Throws<ArgumentException>(() => acc1.Withdraw(isNotValid));
        }

        [TestMethod]
        public void Test_Withdraw_ThrowException_InsufficientFunds()
        {
            // 1. Arrange (Подготовка)
            var acc1 = new BankAccount("Иванов Иван", 1000m);
            var isNotValid = 1001m;

            // 2. Act & 3. Assert
            Assert.Throws<ArgumentException>(() => acc1.Withdraw(isNotValid));
        }

        [TestMethod]
        public void Test_Withdraw()
        {
            // 1. Arrange (Подготовка)
            var acc1 = new BankAccount("Иванов Иван", 1000m);
            var isValid = 999m;

            // 2. Act 
            acc1.Withdraw(isValid);
            var expectedBalance = 1m;

            //3. Assert
            Assert.AreEqual(expectedBalance, acc1.Balance, "Баланс после снятия должен уменьшиться на сумму снятия.");
        }

        [TestMethod]
        public void Test_Deposit_ThrowException_IsNotValid()
        {
            // 1. Arrange (Подготовка)
            var acc1 = new BankAccount("Иванов Иван", 1000m);
            var isNotValid = -100m;

            // 2. Act & 3. Assert
            Assert.Throws<ArgumentException>(() => acc1.Deposit(isNotValid));
        }

        [TestMethod]
        public void Test_Deposit()
        {
            // 1. Arrange (Подготовка)
            var acc1 = new BankAccount("Иванов Иван", 1000m);
            var isValid = 100m;

            // 2. Act 
            acc1.Deposit(isValid);
            var expectedBalance = 1100m;

            //3. Assert
            Assert.AreEqual(expectedBalance, acc1.Balance, "Баланс должен увеличится на сумму пополнения!");
        }

        [TestMethod]
        public void Test_Transfer_ThrowException_ThisAccount()
        {
            // 1. Arrange (Подготовка)
            var acc1 = new BankAccount("Иванов Иван", 1000m);
            var isValid = 500m;

            // 2. Act & 3. Assert
            Assert.Throws<ArgumentException>(() => acc1.Transfer(acc1, isValid)); 
        }

        [TestMethod]
        public void Test_BankAccountIndex_ThrowException()
        {
            // 1. Arrange (Подготовка)
            BankAccount acc1 = null;
            var acc2 = new BankAccount("Иванов Иван", 1000m);
            var isValid = 500m;

            // 2. Act & 3. Assert
            Assert.Throws<ArgumentException>(() => acc2.Transfer(acc1, isValid));
        }

        [TestMethod]
        public void Test_Transfer()
        {
            // 1. Arrange (Подготовка)
            var acc1 = new BankAccount("Иванов Иван", 1000m);
            var acc2 = new BankAccount("Петров Петр", 500m);
            var isValid = 499m;

            // 2. Act 
            acc2.Transfer(acc1, isValid);
            var expectedAcc1Balance = 1000m - 499m;
            var expectedAcc2Balance = 1000m + 499m;

            //3. Assert
            Assert.AreEqual(expectedAcc1Balance, acc1.Balance, "После перевода баланс должен уменьшиться на сумму снятия!");
            Assert.AreEqual(expectedAcc2Balance, acc2.Balance, "После перевода баланс должен увеличиться на сумму пополнения!");
        }
    }
}
