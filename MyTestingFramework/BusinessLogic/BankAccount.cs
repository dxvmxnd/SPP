using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MyTestingFramework.BusinessLogic;

public class BankAccount
{
    public string Owner { get; private set; }
    public double Balance { get; private set; }
    private List<Transaction> _transactions = new();

    public BankAccount(string owner, double initialBalance)
    {
        if (initialBalance < 0) throw new ArgumentException("Initial balance cannot be negative");
        Owner = owner;
        Balance = initialBalance;
    }

    public void Deposit(double amount)
    {
        if (amount <= 0) return;
        
        Balance += amount;
        _transactions.Add(new Transaction(amount, "Deposit"));
    }

    public bool Withdraw(double amount)
    {
        if (amount <= 0 || amount > Balance) return false;

        Balance -= amount;
        _transactions.Add(new Transaction(-amount, "Withdrawal"));
        return true;
    }

    public List<Transaction> GetTransactions() => _transactions.ToList();

    // Асинхронный метод для имитации запроса истории из "облака"
    public async Task<int> GetTransactionCountAsync()
    {
        await Task.Delay(100); // имитация задержки
        return _transactions.Count;
    }
}