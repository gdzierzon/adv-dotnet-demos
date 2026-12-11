namespace Banking;

public class BankAccount
{
    public string AccountHolder { get; }
    public decimal Balance { get; private set; }
    public bool IsFrozen { get; private set; }

    public BankAccount(string accountHolder, decimal openingBalance = 0m)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(accountHolder);
        ArgumentOutOfRangeException.ThrowIfNegative(openingBalance);

        AccountHolder = accountHolder;
        Balance = openingBalance;
    }

    public void Deposit(decimal amount)
    {
        EnsureNotFrozen();
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);

        Balance += amount;
    }

    public void Withdraw(decimal amount)
    {
        EnsureNotFrozen();
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);

        if (amount > Balance)
        {
            throw new InvalidOperationException("Insufficient funds for withdrawal.");
        }

        Balance -= amount;
    }

    public void TransferTo(BankAccount destination, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(destination);

        if (ReferenceEquals(this, destination))
        {
            throw new InvalidOperationException("Cannot transfer to the same account.");
        }

        Withdraw(amount);
        destination.Deposit(amount);
    }

    public void Freeze() => IsFrozen = true;

    public void Unfreeze() => IsFrozen = false;

    private void EnsureNotFrozen()
    {
        if (IsFrozen)
        {
            throw new InvalidOperationException("Account is frozen.");
        }
    }
}
