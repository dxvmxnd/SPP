using System;
using System.Threading.Tasks;
using MyTestingFramework.Framework;
using MyTestingFramework.BusinessLogic;

namespace MyTestingFramework.Tests;

[MyTestClass]
public class AccountTests
{
    private BankAccount _account;

    // Метод подготовки (выполнится перед каждым тестом)
    [MyBefore]
    public void Setup()
    {
        _account = new BankAccount("Test User", 1000);
    }

    [MyTest(Description = "Проверка начального баланса", Priority = 1)]
    public void InitialBalance_ShouldBeCorrect()
    {
        MyAssert.AreEqual(1000.0, _account.Balance);
    }

    [MyTest(Description = "Проверка пополнения счета")]
    public void Deposit_ShouldIncreaseBalance()
    {
        _account.Deposit(500);
        MyAssert.GreaterThan((int)_account.Balance, 1000);
    }

    // Тест с параметрами
    [MyTestCase(200.0, 800.0)]
    [MyTestCase(500.0, 500.0)]
    [MyTest(Description = "Параметризованный тест снятия средств")]
    public void Withdraw_ShouldDecreaseBalance(double amount, double expectedBalance)
    {
        _account.Withdraw(amount);
        MyAssert.AreEqual(expectedBalance, _account.Balance);
    }

    [MyTest(Description = "Проверка владельца (строковые методы)")]
    public void OwnerName_ShouldStartWithCorrectPrefix()
    {
        MyAssert.StartsWith("Test", _account.Owner);
    }

    [MyTest(Description = "Проверка списка транзакций")]
    public void Transactions_ShouldNotBeEmptyAfterDeposit()
    {
        _account.Deposit(100);
        var txs = _account.GetTransactions();
        MyAssert.IsNotEmpty(txs); // Мы добавим этот метод в MyAssert ниже, либо используй IsFalse(txs.Count == 0)
    }

    // Асинхронный тест
    [MyTest(Description = "Асинхронная проверка количества транзакций")]
    public async Task AsyncTransactionCount_ShouldWork()
    {
        _account.Deposit(100);
        int count = await _account.GetTransactionCountAsync();
        MyAssert.AreEqual(1, count);
    }

    [MyTest(Description = "Этот тест будет пропущен", Skip = true)]
    public void SkippedTest()
    {
        MyAssert.IsTrue(false);
    }
}