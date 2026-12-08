using System;

namespace InheritanceDemo.Finance
{
    class CertificateOfDeposit : Account
    {
        public CertificateOfDeposit(decimal initialBalance) : base(initialBalance)
        {
        }

        // Sealed override: subclasses of CertificateOfDeposit cannot override Withdraw further
        public sealed override void Withdraw(decimal amount)
        {
            decimal penalty = amount * 0.10m;
            Balance -= (amount + penalty);
            Console.WriteLine("  [CD] Withdrew {0:C} + 10% penalty ({1:C}); Balance = {2:C}",
                amount, penalty, Balance);
        }
    }
}
