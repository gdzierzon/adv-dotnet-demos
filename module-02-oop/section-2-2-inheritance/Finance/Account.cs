using System;

namespace InheritanceDemo.Finance
{
    class Account
    {
        public decimal Balance { get; protected set; }

        public Account(decimal initialBalance)
        {
            Balance = initialBalance;
        }

        public virtual void Withdraw(decimal amount)
        {
            Balance -= amount;
            Console.WriteLine("  [Account] Withdrew {0:C}; Balance = {1:C}", amount, Balance);
        }
    }
}
