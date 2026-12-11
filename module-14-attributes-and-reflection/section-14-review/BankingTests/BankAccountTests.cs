using Banking;

namespace BankingTests;

/// <summary>
/// Module 14 Review: Real-world Attributes &amp; Reflection in action!
/// The MSTest runner loads BankingTests.dll via reflection, discovers classes marked [TestClass]
/// and methods marked [TestMethod], runs [TestInitialize] before each test, and passes [DataRow]
/// arguments via late-bound MethodInfo.Invoke — ignoring any helper method without [TestMethod].
///
/// Naming convention used: MethodName_StateUnderTest_ExpectedBehavior
/// </summary>
[TestClass]
public sealed class BankAccountTests
{
    private BankAccount _account = null!;

    [TestInitialize]
    public void TestInitialize()
    {
        // Discovered and invoked automatically by the test runner before every [TestMethod].
        _account = CreateStandardAccount(openingBalance: 100.00m);
    }

    // ─── Constructor tests ───────────────────────────────────────────────────

    [TestMethod]
    public void Constructor_ValidInputs_SetsHolderAndOpeningBalance()
    {
        // Arrange & Act
        var account = new BankAccount("Ada Lovelace", 250.00m);

        // Assert
        Assert.AreEqual("Ada Lovelace", account.AccountHolder);
        Assert.AreEqual(250.00m, account.Balance);
        Assert.IsFalse(account.IsFrozen);
    }

    [TestMethod]
    public void Constructor_NegativeOpeningBalance_ThrowsArgumentOutOfRangeException()
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => new BankAccount("Ada Lovelace", -10.00m));
    }

    [TestMethod]
    [DataRow("")]
    [DataRow("   ")]
    public void Constructor_BlankAccountHolder_ThrowsArgumentException(string invalidHolder)
    {
        Assert.ThrowsExactly<ArgumentException>(() => new BankAccount(invalidHolder, 50.00m));
    }

    // ─── Deposit tests ───────────────────────────────────────────────────────

    [TestMethod]
    [DataRow(10.00, 110.00)]
    [DataRow(50.25, 150.25)]
    [DataRow(1000.00, 1100.00)]
    public void Deposit_PositiveAmount_IncreasesBalance(double depositAmount, double expectedBalance)
    {
        // Act
        _account.Deposit((decimal)depositAmount);

        // Assert
        Assert.AreEqual((decimal)expectedBalance, _account.Balance);
    }

    [TestMethod]
    [DataRow(0.00)]
    [DataRow(-25.00)]
    public void Deposit_ZeroOrNegativeAmount_ThrowsArgumentOutOfRangeException(double invalidAmount)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _account.Deposit((decimal)invalidAmount));
    }

    [TestMethod]
    public void Deposit_WhenAccountIsFrozen_ThrowsInvalidOperationException()
    {
        // Arrange
        _account.Freeze();

        // Act & Assert
        Assert.ThrowsExactly<InvalidOperationException>(() => _account.Deposit(25.00m));
    }

    // ─── Withdraw tests ──────────────────────────────────────────────────────

    [TestMethod]
    public void Withdraw_ValidAmount_DecreasesBalance()
    {
        // Act
        _account.Withdraw(40.00m);

        // Assert
        Assert.AreEqual(60.00m, _account.Balance);
    }

    [TestMethod]
    public void Withdraw_ExactBalance_LeavesZeroBalance()
    {
        // Act
        _account.Withdraw(100.00m);

        // Assert
        Assert.AreEqual(0.00m, _account.Balance);
    }

    [TestMethod]
    public void Withdraw_InsufficientFunds_ThrowsInvalidOperationException()
    {
        Assert.ThrowsExactly<InvalidOperationException>(() => _account.Withdraw(150.00m));
    }

    [TestMethod]
    [DataRow(0.00)]
    [DataRow(-5.00)]
    public void Withdraw_ZeroOrNegativeAmount_ThrowsArgumentOutOfRangeException(double invalidAmount)
    {
        Assert.ThrowsExactly<ArgumentOutOfRangeException>(() => _account.Withdraw((decimal)invalidAmount));
    }

    [TestMethod]
    public void Withdraw_WhenAccountIsFrozen_ThrowsInvalidOperationException()
    {
        // Arrange
        _account.Freeze();

        // Act & Assert
        Assert.ThrowsExactly<InvalidOperationException>(() => _account.Withdraw(10.00m));
    }

    // ─── TransferTo tests ────────────────────────────────────────────────────

    [TestMethod]
    public void TransferTo_ValidDestinationAndAmount_MovesFundsBetweenAccounts()
    {
        // Arrange
        var savings = new BankAccount("Grace Hopper", 50.00m);

        // Act
        _account.TransferTo(savings, 35.00m);

        // Assert
        Assert.AreEqual(65.00m, _account.Balance);
        Assert.AreEqual(85.00m, savings.Balance);
    }

    [TestMethod]
    public void TransferTo_SameAccount_ThrowsInvalidOperationException()
    {
        Assert.ThrowsExactly<InvalidOperationException>(() => _account.TransferTo(_account, 10.00m));
    }

    [TestMethod]
    public void TransferTo_NullDestination_ThrowsArgumentNullException()
    {
        Assert.ThrowsExactly<ArgumentNullException>(() => _account.TransferTo(null!, 10.00m));
    }

    // ─── Helper method (NOT a test) ──────────────────────────────────────────

    // Because this method has NO [TestMethod] attribute, MSTest's reflection scanner ignores it.
    private static BankAccount CreateStandardAccount(decimal openingBalance)
        => new("Grace Hopper", openingBalance);
}
