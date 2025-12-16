using System;

namespace PracticeTasks
{
    class BankAccount
    {
        public string accountNumber;
        public double balance;

        public BankAccount(string accountNumber, double initialBalance)
        {
            this.accountNumber = accountNumber;
            this.balance = initialBalance;
        }

        public void Deposit(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Неверная сумма пополнения");
                return;
            }
            balance = balance + amount;
            Console.WriteLine("Пополнение на " + amount);
        }

        public void Withdraw(double amount)
        {
            if (amount <= 0)
            {
                Console.WriteLine("Неверная сумма снятия");
                return;
            }
            if (amount > balance)
            {
                Console.WriteLine("Недостаточно средств");
                return;
            }
            balance = balance - amount;
            Console.WriteLine("Снято " + amount);
        }

        public void ShowBalance()
        {
            Console.WriteLine("Счёт: " + accountNumber + ", Баланс: " + balance);
        }
    }

    class Program
    {
        static void Main()
        {
            var acc = new BankAccount("40817810000000000001", 1000m);
            acc.ShowBalance();
            acc.Deposit(500.50m);
            acc.ShowBalance();
            var ok = acc.Withdraw(200m);
            Console.WriteLine(ok ? "Снятие успешно" : "Не хватает средств");
            acc.ShowBalance();
            ok = acc.Withdraw(2000m);
            Console.WriteLine(ok ? "Снятие успешно" : "Не хватает средств");
            acc.ShowBalance();
        }
    }
}
