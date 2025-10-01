namespace DZ_ISRPO_LABA_7
{
    internal class BankAccount
    {
        public string AcountNumber;
        private decimal Balance = 0m;

        public void Deposit(decimal amount)
        {
            if (amount > 0)
            {
                Balance += amount;
                Console.WriteLine($"Пополнение:{amount} .Тукущий баланс: {Balance}");
            }
        }

        public void Withdraw(decimal amount)
        {
            if (amount > 0 && amount <= Balance)
            {
                Balance -= amount;
                Console.WriteLine($"Снятие: {amount} . Остаток: {Balance}");
            }
            else
            {
                Console.WriteLine("Недостаточно средств!");
            }

        }

        public void PrintBalance()
        {
            Console.WriteLine($"Текущий баланс: {Balance}");
        }
    }
}
