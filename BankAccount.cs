using System;

namespace BankAccountApp
{
    public class BankAccount
    {
        public string AccountNumber;
        public double Balance;

        public BankAccount()
        {
            Balance = 0;
        }

        public string Deposit(double amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                return $"Внесено {amount}. Текущий баланс: {Balance}";
            }
            return "Сумма должна быть положительной";
        }

        public string Withdraw(double amount)
        {
            if (amount > Balance)
            {
                return $"Недостаточно средств. Текущий баланс: {Balance}";
            }
            else if (amount > 0)
            {
                Balance -= amount;
                return $"Снято {amount}. Текущий баланс: {Balance}";
            }
            return "Сумма должна быть положительной";
        }
    }
}