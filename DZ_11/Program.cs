using Laba13.BankAccounts;
using Laba13.Houses;
using System.Reflection;
using System;
using Laba14;

namespace Laba13
{
    public static class Laba13
    {
        private static void Main()
        {
            Task1();
            Homework1();
            Task2();
            Homework2();
        }

        private static void Task1()
        {
            Console.WriteLine("Упражнение 13");

            BankAccount account = new BankAccount("Иванов Иван", 1000m, TypesOfAccount.Current);

            account.Deposit(500m); 
            account.Withdraw(200m); 

            Console.WriteLine("--- Первая транзакция ---");
            account[1].PrintInfo(); 

            Console.WriteLine("--- Вторая транзакция ---");
            account[2].PrintInfo();

            account.DumpToScreen();
        }

        private static void Homework1()
        {
            Console.WriteLine("Домашнее задание 13");

            City city = new City();

            city.Houses[0] = Creator.CreateBuild();
            city.Houses[1] = Creator.CreateBuild(30, 10, 200, 5);

            Console.WriteLine("Первое здание в городе:");
            city[1].PrintInfo();

            Console.WriteLine("Второе здание в городе:");
            city[2].PrintInfo();
        }

        private static void Task2()
        {
            Console.WriteLine("Упражнение 14.2");

            Type type = typeof(RationalNumber);

            object[] attributes = type.GetCustomAttributes(typeof(DeveloperInfoAttribute), false);

            Console.WriteLine("Информация о разработчиках класса RationalNumber:");

            foreach (DeveloperInfoAttribute attr in attributes)
            {
                Console.WriteLine($"- Разработчик: {attr.DeveloperName}, Дата: {attr.DevelopmentDate}");
            }
        }

        private static void Homework2()
        {
            Type houseType = typeof(House);

            object[] attributes = houseType.GetCustomAttributes(typeof(DeveloperOrganizationAttribute), false);

            foreach (DeveloperOrganizationAttribute attr in attributes)
            {
                Console.WriteLine($"Разработчик: {attr.DeveloperName}\nОрганизация: {attr.Organization}");
            }
        }
    }
}