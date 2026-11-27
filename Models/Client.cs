using System.Globalization;

namespace ConsoleApp3
{
    class Client : Person
    {
        private decimal balance;

        public decimal Balance
        {
            get { return balance; }
        }

        public Client(string username, string password, decimal balance)
            : base(username, password)
        {
            this.balance = balance;
        }
        public override string GetRole()
        {
            return "client";
        }
        public bool Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                return false;
            }
            balance = balance + amount;
            return true;
        }
        public bool Withdraw(decimal amount)
        {
            if (amount <= 0 || amount > balance)
            {
                return false;
            }
            balance = balance - amount;
            return true;
        }
        public override string ToFileLine()
        {
            return Username + ";" + Password + ";" + GetRole() + ";" + balance.ToString(CultureInfo.InvariantCulture);
        }
    }
}
